#:property TargetFramework=net10.0
#:property PublishAot=false

// Builds vista.ico from the SVG files beside this one. Run it after changing a drawing:
//
//     dotnet run src/Vista.Application.Desktop/Assets/Icon/BuildIcon.cs
//
// Microsoft Edge draws each size at exactly that many pixels, each from the drawing made for it, so the small sizes
// stay clear; this file only packs the pictures. It needs Windows and Edge, and it runs by hand, never in the build:
// the file it writes is committed. The application project leaves this file out of its own compilation.
namespace Vista.Icon
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics;
    using System.IO;
    using System.Runtime.CompilerServices;
    using System.Threading.Tasks;

    /// <summary>Draws each size of Vista's icon and writes the icon file.</summary>
    internal static class BuildIcon
    {
        /// <summary>Each size in the icon file and the drawing it comes from; Windows shows the nearest.</summary>
        private static readonly (int Size, string Source)[] Frames =
        [
            (16, "vista-16.svg"),
            (20, "vista-24.svg"),
            (24, "vista-24.svg"),
            (32, "vista.svg"),
            (40, "vista.svg"),
            (48, "vista.svg"),
            (64, "vista.svg"),
            (256, "vista.svg"),
        ];

        /// <summary>Draws every size, then writes vista.ico.</summary>
        /// <returns>A task that completes when the file is written.</returns>
        public static async Task Main()
        {
            string folder = IconFolder();
            string edge = EdgePath();
            string profile = Directory.CreateTempSubdirectory("vista-icon-").FullName;
            List<byte[]> pictures = [];
            foreach ((int size, string source) in Frames)
            {
                pictures.Add(await DrawAsync(edge, profile, Path.Combine(folder, source), size));
            }

            await File.WriteAllBytesAsync(Path.Combine(folder, "vista.ico"), IconFile(pictures));
            Directory.Delete(profile, recursive: true);
            Console.WriteLine($"Wrote vista.ico ({Frames.Length} sizes) in {folder}");
        }

        private static string IconFolder([CallerFilePath] string path = "")
        {
            return Path.GetDirectoryName(path) ?? throw new InvalidOperationException("No folder for " + path);
        }

        private static string EdgePath()
        {
            string relative = Path.Combine("Microsoft", "Edge", "Application", "msedge.exe");
            string x86 = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86), relative);
            string native = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), relative);
            if (File.Exists(x86))
            {
                return x86;
            }

            return File.Exists(native) ? native : throw new FileNotFoundException("Edge is not installed.", x86);
        }

        // Draws one SVG at size by size pixels, on a transparent background, and returns the PNG. The drawing goes on
        // a page of its own at the top left: Edge lays a page out wider than a small window, so an SVG opened
        // directly is centered in that width, and at 256 pixels the screenshot would cut off its right half.
        private static async Task<byte[]> DrawAsync(string edge, string profile, string source, int size)
        {
            string picture = Path.Combine(profile, $"{size}.png");
            string page = Path.Combine(profile, $"{size}.html");
            string image = $"<img src=\"{new Uri(source).AbsoluteUri}\" width=\"{size}\" height=\"{size}\">";
            await File.WriteAllTextAsync(page, $"<html><body style=\"margin:0\">{image}</body></html>");
            ProcessStartInfo start = new ProcessStartInfo(edge)
            {
                UseShellExecute = false,
                RedirectStandardError = true,
            };
            start.ArgumentList.Add("--headless=new");
            start.ArgumentList.Add("--disable-gpu");
            start.ArgumentList.Add("--hide-scrollbars");
            start.ArgumentList.Add("--force-device-scale-factor=1");
            start.ArgumentList.Add("--default-background-color=00000000");
            start.ArgumentList.Add($"--user-data-dir={profile}");
            start.ArgumentList.Add($"--window-size={size},{size}");
            start.ArgumentList.Add($"--screenshot={picture}");
            start.ArgumentList.Add(new Uri(page).AbsoluteUri);
            using Process edgeProcess = Process.Start(start)
                ?? throw new InvalidOperationException("Edge did not start");
            await edgeProcess.StandardError.ReadToEndAsync();
            await edgeProcess.WaitForExitAsync();
            return await File.ReadAllBytesAsync(picture);
        }

        // An icon file is a header, one 16-byte entry per size, then each picture; Windows reads PNG at every size.
        private static byte[] IconFile(List<byte[]> pictures)
        {
            using MemoryStream file = new MemoryStream();
            using BinaryWriter writer = new BinaryWriter(file);
            writer.Write((ushort)0);
            writer.Write((ushort)1);
            writer.Write((ushort)Frames.Length);
            int offset = 6 + (16 * Frames.Length);
            for (int index = 0; index < Frames.Length; index++)
            {
                WriteEntry(writer, Frames[index].Size, pictures[index].Length, offset);
                offset += pictures[index].Length;
            }

            pictures.ForEach(writer.Write);
            writer.Flush();
            return file.ToArray();
        }

        private static void WriteEntry(BinaryWriter writer, int size, int length, int offset)
        {
            byte side = size >= 256 ? (byte)0 : (byte)size;
            writer.Write(side);
            writer.Write(side);
            writer.Write((byte)0);
            writer.Write((byte)0);
            writer.Write((ushort)1);
            writer.Write((ushort)32);
            writer.Write(length);
            writer.Write(offset);
        }
    }
}

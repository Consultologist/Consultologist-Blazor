# Removing an image's EXIF data: four ways compared

**Date: 2026-12-25.** Measured on the owner's word, for R364 (`design-rulings.md`): an
`image` input is refused at publish until a way to remove EXIF data is measured and ruled.
Nothing here is a ruling. The two test images were made for the test and hold invented
values only.

## Setup

- **The images:** one JPEG (15,699 bytes) and one PNG (3,054 bytes), 640 by 480, a colour
  gradient with a rectangle. Planted in each: EXIF (camera make, artist, description, date,
  GPS position), a comment, and in the JPEG also XMP, IPTC and an ICC colour profile. A
  second pair has the EXIF orientation tag set to 6 (the picture is stored on its side).
- **Checked after each removal:** what an independent reader (MetadataExtractor 2.10.0)
  still finds; whether any planted text is still in the bytes; whether the pixels changed;
  whether two runs give the same bytes; whether the picture is turned upright.
- **Files:** `/home/factory/Projects/M40/scratch-exif/`, outside the repository.

## Result

| Way | JPEG: what is left | PNG: what is left | Pixels | Upright |
|---|---|---|---|---|
| **Magick.NET 15.1.2,** `AutoOrient` then `Strip` | nothing | the `tIME` chunk (a time stamp); no planted text | JPEG encoded again, a small loss (error 0.0008); PNG the same | yes, for both |
| the same, with the ICC profile put back | the ICC profile | the `tIME` chunk | the same | yes |
| **SkiaSharp 3.119.4,** decode and encode | an ICC profile it writes itself | nothing | JPEG encoded again, a larger loss (0.0096 at quality 90); PNG the same | **no:** it reads a JPEG's orientation and does not apply it; it does not read a PNG's |
| **ExifLibNet 2.1.4,** properties cleared | **the comment, XMP and IPTC, with their planted text** | **all the EXIF data** | unchanged | no |
| **Own code,** dropping metadata segments (JPEG) and chunks (PNG) | the ICC profile | nothing | **unchanged, bit for bit** | **no:** the tag is gone and the picture stays on its side |

- **Every way gave the same bytes on two runs.** The record keeps the stored file's hash, so
  this matters.
- **ExifLibNet does not do the job:** it leaves planted text in both files.
- **ImageSharp 3.2.1 was not measured.** Its build stops without a licence key from its
  maker ("No Six Labors license found"). No key was sought.
- **Time:** under 60 ms for each on these small files; not a fair speed test.

## Two points checked after the first run

- **Licences, read from each package's own description:** Magick.NET 15.1.2 is Apache 2.0;
  SkiaSharp 3.119.4 and ExifLibNet 2.1.4 are MIT; MetadataExtractor 2.10.0 is Apache 2.0.
- **Magick.NET can be limited to JPEG and PNG.** With a policy that denies every decoder and
  then allows those two, both test images were still cleaned and turned upright, and four
  other things were refused: writing a GIF, reading an SVG, reading a text file, and the
  built-in gradient. It reads a file by its content and not its name: JPEG bytes named
  `.png` were read as a JPEG. A rule denying every module also denied JPEG, so that rule is
  not used. The native code for Linux is 38 MB.

## Memory and time on large images (measured later the same day, for R457)

Magick.NET 15.1.2, the Q8 build, under the JPEG-and-PNG policy, doing the whole of R371 on
images of invented noise (the hardest content to encode). Each run was its own process;
"peak" is the process's highest resident memory, which starts at 37 MB.

| Size | JPEG: time, peak | PNG: time, peak |
|---|---|---|
| 12 million pixels (4000 by 3000) | 0.6 s, 161 MB | 4.0 s, 154 MB |
| 24 million (6000 by 4000) | 1.2 s, 271 MB | 7.7 s, 274 MB |
| 50 million (8660 by 5774) | 2.1 s, 510 MB | 15.1 s, 528 MB |
| 100 million (12000 by 8334) | 4.0 s, 951 MB | 33.3 s, 1,016 MB |

- **Memory is about 10 MB for each million pixels,** whatever the file's size on disk.
- **A picture's size is read without decoding it:** 60 to 72 ms and 13 MB for the
  100-million-pixel files. So the pixel limit can be checked before any pixel is decoded.
- **Magick's own area limit refuses at once:** with the limit at 50 million pixels, a larger
  file was refused in 50 ms with no rise in memory.
- **A memory limit that is too small changes the output.** With the limit at 128 MiB, the
  24-million-pixel JPEG was still cleaned, at half the memory, but its bytes differed (6.99
  MB against 6.64 MB, another hash), the same on each run. With the limit at 512 MiB the
  bytes were those of no limit. So the memory limit must sit well above what the pixel
  limit needs, or the stored hash depends on a setting.
- **The single-platform package gives the same bytes.** `Magick.NET-Q8-x64` 15.1.2 cleaned
  the 24-million-pixel JPEG and the 12-million-pixel PNG to the same hashes as the package
  first measured, with the same memory. Built, it ships three native libraries (Windows,
  Linux, Linux with musl), 103 MB in all.
- The times were taken while another process was busy on the machine; they are upper
  bounds. A real photograph compresses far faster than noise as a PNG.

## What this does not show

- An embedded thumbnail, a maker note, a second image in the file, or a file that is
  damaged or made to attack a decoder. Real photographs from a phone.
- Large files, and memory use.
- Whether an ICC profile can hold text that identifies a person or a device.

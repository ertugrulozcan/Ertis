using System.Net;
using SixLabors.ImageSharp.Formats;
using SixLabors.ImageSharp.Formats.Bmp;
using SixLabors.ImageSharp.Formats.Gif;
using SixLabors.ImageSharp.Formats.Jpeg;
using SixLabors.ImageSharp.Formats.Pbm;
using SixLabors.ImageSharp.Formats.Png;
using SixLabors.ImageSharp.Formats.Tga;
using SixLabors.ImageSharp.Formats.Tiff;
using SixLabors.ImageSharp.Formats.Webp;

using ImageProcessingException = Ertis.ImageProcessing.Exceptions.ImageProcessingException;

namespace Ertis.ImageProcessing;

public static class FormatEncoder
{
	#region Methods
	
	public static IImageEncoder GetDefaultFormatter(ImageFormat format, ImageOptions? options = null)
	{
		if (options?.Quality is < 1 or > 100 && format is ImageFormat.Jpeg or ImageFormat.Webp)
		{
			throw new ImageProcessingException(HttpStatusCode.BadRequest, "Quality must be between 1 and 100.", "InvalidQuality");
		}
		
		var isLossless = options?.Lossless ?? false;
		
		return format switch
		{
			ImageFormat.Bmp => new BmpEncoder(),
			ImageFormat.Gif => new GifEncoder(),
			ImageFormat.Jpeg => new JpegEncoder
			{
				Quality = options?.Quality ?? Constants.DefaultQuality,
				Interleaved = true
			},
			ImageFormat.Pbm => new PbmEncoder(),
			ImageFormat.Png => new PngEncoder
			{
				// The level is the (lossless) compression level, 0 (no compression), 1 (the fastest) to 9 (the smallest); the default is 6
				CompressionLevel = options?.Level is >= 0 and <= 9 ? (PngCompressionLevel) options.Level.Value : PngCompressionLevel.DefaultCompression
			},
			ImageFormat.Tga => new TgaEncoder(),
			ImageFormat.Tiff => new TiffEncoder(),
			ImageFormat.Webp => new WebpEncoder
			{
				Quality = options?.Quality ?? Constants.DefaultQuality,
				Method = options?.Level != null && Enum.IsDefined(typeof(WebpEncodingMethod), options.Level) ? (WebpEncodingMethod)(object) options.Level : WebpEncodingMethod.Level2,
				FileFormat = isLossless ? WebpFileFormatType.Lossless : WebpFileFormatType.Lossy,
				NearLossless = isLossless && (options?.NearLossless ?? false),
				NearLosslessQuality = options?.NearLosslessQuality ?? 80
			},
			_ => throw new ArgumentOutOfRangeException(nameof(format), format, null)
		};
	}
	
	#endregion
}
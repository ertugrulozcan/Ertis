// ReSharper disable PropertyCanBeMadeInitOnly.Global
// ReSharper disable UnusedAutoPropertyAccessor.Global
namespace Ertis.ImageProcessing;

public class ImageOptions
{
	#region Properties
	
	public int? Quality { get; set; }
	
	public int? Level { get; set; }
	
	public bool StripMetadata { get; set; }
	
	public bool Lossless { get; set; }
	
	public bool NearLossless { get; set; }
	
	public int? NearLosslessQuality { get; set; }
	
	#endregion
}
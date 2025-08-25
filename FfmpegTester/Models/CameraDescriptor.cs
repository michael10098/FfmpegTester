namespace FfmpegTester.Models
{
    public class CameraDescriptor
    {
        public int ID { get; set; }
        public string? Name { get; set; }
        public string? GuidString { get; set; }
        public bool Quality { get; set; }
        public bool Started { get; set; }
        public string? FfmpegArguments { get; set; }
        public string? VCodec { get; set; }
        public string? ACodec { get; set; }
        public bool? UseDASH { get; set; }
    }
}

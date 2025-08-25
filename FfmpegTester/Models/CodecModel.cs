using Microsoft.AspNetCore.Mvc.Rendering;

namespace FfmpegTester.Models
{
    public class CodecModel
    {
        public string? PreviousUrl { get; set; }
        public string? VcodecItemSelected { get; set; }
        public SelectList? VcodecItems { get; set; }
        public string? AcodecItemSelected { get; set; }
        public SelectList? AcodecItems { get; set; }
        public bool DASHChecked { get; set; }
    }
}

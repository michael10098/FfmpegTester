namespace FfmpegTester.Models
{
    public class HardwareInfoModel
    {
        public HardwareInfoModel() { }

        // make a copy of the HardwareInfoModel
        public HardwareInfoModel(HardwareInfoModel newHardwareInfoModel)
        {
            Hardware = newHardwareInfoModel.Hardware;
            Subhardware = newHardwareInfoModel.Subhardware;
            Name = newHardwareInfoModel.Name;
            Type = newHardwareInfoModel.Type;
            Value = newHardwareInfoModel.Value;
        }

        public string Hardware { get; set; } = string.Empty;
        public string Subhardware { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public string Value { get; set; } = string.Empty;
    }
}

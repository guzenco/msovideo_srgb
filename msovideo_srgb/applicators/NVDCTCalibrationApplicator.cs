using System.Collections.Generic;

namespace msovideo_srgb
{
    public class NVDCTCalibrationApplicator : CalibrationApplicator
    {
        private uint DisplayId { get; }

        private NVDCTCalibrationApplicator(Display display, uint displayId) : base(display)
        {
            DisplayId = displayId;
        }

        public override string Name => "NVDCT";

        public override bool CanClamp => true;
        public override bool CanClampSDR => true;

        public override bool IsCalibrationActiveSDR => NVDisplayColorManager.IsDisplayColorTransformActive(DisplayId);

        public override bool SupportDithering => true;
        public override Dithering Dithering
        {
            get
            {
                return NVDisplayColorManager.GetDithering(DisplayId);
            }
            set
            {
                if(value != null)
                {
                    NVDisplayColorManager.SetDithering(DisplayId, value);
                }
            }
        }

        public override List<string> Warnings
        {
            get
            {
                List<string> warnings = new List<string>();

                if (Display.HdrActive && Display.AcmActive)
                {
                    warnings.Add("HDR or ACM is active - cannot clamp");
                }
                else if (Display.HdrActive)
                {
                    warnings.Add("HDR is active - cannot clamp");
                }
                else if (Display.AcmActive)
                {
                    warnings.Add("ACM is active - cannot clamp");
                }

                return warnings;
            }
        }

        public static CalibrationApplicator Init(Display display)
        {
            if (!NVDisplayColorManager.Initialized) return null;

            uint? displayId = NVDisplayColorManager.GetDisplayId(display.TargetAdapterId, display.TargetId);

            if (displayId == null) return null;

            return new NVDCTCalibrationApplicator(display, displayId.Value);
        }

        public override void UnapplySDR()
        {
            if (IsCalibrationActiveSDR)
            {
                //NVDisplayColorManager.ClearDisplayCalibtarion(DisplayId);
            }
        }

        public override void ApplySDR(Calibration calibration, ReportSettings reportSettings)
        {
            NVDisplayColorManager.TestDisplayColorTransform(DisplayId);
            //NVDisplayColorManager.SetDisplayColorTransform(DisplayId, calibration);
        }
    }
}

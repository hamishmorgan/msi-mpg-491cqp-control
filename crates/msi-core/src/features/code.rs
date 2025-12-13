//! Feature code type and constants

use crate::encoding::bcd_ascii;
use crate::error::Result;

/// Feature code identifier (20-bit value)
///
/// Represents a monitor feature as a 20-bit integer. Feature codes are encoded
/// as 5 BCD-ASCII bytes for the wire protocol, but stored internally as integers
/// for clarity and type safety.
///
/// The wire format uses [`crate::encoding::bcd_ascii`] encoding:
/// - 0x0-0x9 → '0'-'9' (0x30-0x39)
/// - 0xA-0xF → ':;<=>?' (0x3A-0x3F)
///
/// # Examples
///
/// ```
/// # use msi_core::features::FeatureCode;
/// // Constants are defined as hex values
/// assert_eq!(FeatureCode::BRIGHTNESS.value(), 0x400);
/// assert_eq!(FeatureCode::KVM_MODE.value(), 0x8E0);
///
/// // Encode to wire format when needed
/// assert_eq!(FeatureCode::BRIGHTNESS.encode(), *b"00400");
/// assert_eq!(FeatureCode::KVM_MODE.encode(), *b"008>0");
/// ```
#[derive(Copy, Clone, PartialEq, Eq, Hash, PartialOrd, Ord)]
pub struct FeatureCode(u32);

impl FeatureCode {
    /// Maximum value for a 5-nibble (20-bit) feature code
    pub const MAX_VALUE: u32 = 0xFFFFF;

    /// Create a new feature code from a 20-bit value (const-friendly)
    ///
    /// # Panics
    ///
    /// Panics if `value > 0xFFFFF` (20 bits).
    ///
    /// # Example
    /// ```
    /// # use msi_core::features::FeatureCode;
    /// const MY_FEATURE: FeatureCode = FeatureCode::new(0x400);
    /// ```
    #[inline]
    pub const fn new(value: u32) -> Self {
        assert!(value <= Self::MAX_VALUE, "Feature code exceeds 20 bits");
        Self(value)
    }

    /// Create a new feature code, returning `None` if out of range
    ///
    /// # Example
    /// ```
    /// # use msi_core::features::FeatureCode;
    /// assert!(FeatureCode::try_new(0x400).is_some());
    /// assert!(FeatureCode::try_new(0x100000).is_none()); // > 20 bits
    /// ```
    #[inline]
    pub const fn try_new(value: u32) -> Option<Self> {
        if value <= Self::MAX_VALUE {
            Some(Self(value))
        } else {
            None
        }
    }

    /// Decode from BCD-ASCII encoded bytes (wire format)
    ///
    /// # Errors
    ///
    /// Returns an error if any byte is not a valid BCD-ASCII nibble (0x30-0x3F).
    ///
    /// # Example
    /// ```
    /// # use msi_core::features::FeatureCode;
    /// let code = FeatureCode::decode(b"00400").unwrap();
    /// assert_eq!(code, FeatureCode::BRIGHTNESS);
    ///
    /// let kvm = FeatureCode::decode(b"008>0").unwrap();
    /// assert_eq!(kvm, FeatureCode::KVM_MODE);
    /// ```
    pub fn decode(bytes: &[u8; 5]) -> Result<Self> {
        let value = bcd_ascii::decode_n::<5>(bytes)?;
        Ok(Self(value))
    }

    /// Encode to BCD-ASCII bytes (wire format)
    ///
    /// # Example
    /// ```
    /// # use msi_core::features::FeatureCode;
    /// assert_eq!(FeatureCode::BRIGHTNESS.encode(), *b"00400");
    /// assert_eq!(FeatureCode::KVM_MODE.encode(), *b"008>0");
    /// ```
    #[inline]
    pub const fn encode(&self) -> [u8; 5] {
        bcd_ascii::encode_n::<5>(self.0)
    }

    /// Get the raw 20-bit value
    #[inline]
    pub const fn value(&self) -> u32 {
        self.0
    }

    /// Get encoded representation as a string slice
    ///
    /// Note: This allocates a temporary buffer. For repeated use, call `encode()`
    /// once and convert to string.
    pub fn as_encoded_str(&self) -> String {
        let bytes = self.encode();
        // Safety: BCD-ASCII bytes are always valid UTF-8 (0x30-0x3F)
        unsafe { String::from_utf8_unchecked(bytes.to_vec()) }
    }

    // ========================================================================
    // System Information Features (0x100-0x1F0)
    // ========================================================================

    /// Power Status (0x100) - Read (write untested)
    /// Returns 1 when monitor is on. Presumably 0 when in standby.
    /// Writing to control power state has not been tested.
    pub const POWER_STATUS: Self = Self(0x100);

    /// Unknown system code (0x110) - Read-only
    /// Discovered in scan, purpose unknown. Returns 0 at factory reset.
    pub const UNKNOWN_110: Self = Self(0x110);

    /// Serial Number (0x130) - Read-only
    ///
    /// Returns the device serial number as an ASCII string (e.g., "FA8T034100037").
    /// This matches the serial number printed on the back of the monitor.
    pub const SERIAL_NUMBER: Self = Self(0x130);

    /// Serial Number with Checksum (0x131) - Read-only
    ///
    /// Same as SERIAL_NUMBER but with appended checksum byte.
    /// Checksum = sum of ASCII bytes mod 256.
    pub const SERIAL_NUMBER_CHK: Self = Self(0x131);

    /// UART Controller Version (0x140) - Read-only, Device Identifier (p140)
    ///
    /// Returns UART firmware identifier. Used with DISPLAY_CONTROLLER_ID (0x150)
    /// as a two-part fingerprint to identify specific monitor models.
    pub const UART_VERSION: Self = Self(0x140);

    /// Current Picture Mode (0x120) - Read-only
    pub const CUR_MODE: Self = Self(0x120);

    /// Display Controller ID (0x150) - Read-only, Device Identifier (p150)
    ///
    /// Returns display controller board model identifier (e.g., "V59").
    pub const DISPLAY_CONTROLLER_ID: Self = Self(0x150);

    /// FreeSync Status (0x160) - Read-only
    pub const FREESYNC_STATUS: Self = Self(0x160);

    /// System Information (0x170)
    pub const INFORMATION: Self = Self(0x170);

    /// HDR Status (0x190)
    pub const HDR_STATUS: Self = Self(0x190);

    /// Unknown system code (0x1B0) - Read-only
    /// Discovered in scan, returns 15 (0x0F) at factory reset.
    pub const UNKNOWN_1B0: Self = Self(0x1B0);

    /// Firmware Version (0x1C0) - Read-only
    pub const FW_VERSION: Self = Self(0x1C0);

    /// Panel Model (0x1F0) - Read-only
    ///
    /// Returns panel manufacturer and model string.
    /// Example: "SDC QMC490EE01_D01" for Samsung Display QD-OLED panel.
    /// Response includes binary prefix byte (0x12) before ASCII.
    pub const PANEL_MODEL: Self = Self(0x1F0);

    // ========================================================================
    // Gaming Features (0x200-0x2F0)
    // ========================================================================

    /// Gaming Mode (0x200)
    pub const GAMING_MODE: Self = Self(0x200);

    /// Black Equalizer (0x210)
    pub const BLACK_EQUALIZER: Self = Self(0x210);

    /// Response Time (0x220)
    pub const RESPONSE_TIME: Self = Self(0x220);

    /// Motion Blur Free (0x230)
    pub const MOTION_BLUR_FREE: Self = Self(0x230);

    /// HDCR - High Dynamic Contrast Ratio (0x240)
    pub const HDCR: Self = Self(0x240);

    /// FPS Counter Display Toggle (0x250)
    pub const FPS_COUNTER: Self = Self(0x250);

    /// FPS Counter Position (0x251)
    pub const FPS_COUNTER_POSITION: Self = Self(0x251);

    /// Game Timer (0x260)
    pub const GAME_TIMER: Self = Self(0x260);

    /// Game Timer sub-setting (0x261)
    /// Purpose unknown, returns 0 at factory reset.
    pub const GAME_TIMER_261: Self = Self(0x261);

    /// Game Timer sub-setting (0x262)
    /// Purpose unknown, returns 108 (0x6C) at factory reset.
    pub const GAME_TIMER_262: Self = Self(0x262);

    /// Game Timer sub-setting (0x263)
    /// Purpose unknown, returns 0 at factory reset.
    pub const GAME_TIMER_263: Self = Self(0x263);

    /// Crosshair (0x270)
    pub const CROSSHAIR: Self = Self(0x270);

    /// Crosshair Color (0x271)
    pub const CROSSHAIR_COLOR: Self = Self(0x271);

    /// Adaptive Sync / FreeSync (0x280)
    pub const ADAPTIVE_SYNC: Self = Self(0x280);

    /// Unknown Gaming Feature (0x290)
    /// Discovered via USB HID testing, purpose unknown
    /// Observed value: 0 (consistent across tests)
    pub const UNKNOWN_GAMING_290: Self = Self(0x290);

    /// Aspect Ratio (0x2A0)
    /// Display scaling and aspect ratio behavior for non-native resolutions
    /// Values: 0=Auto, 1=4:3, 2=16:9, 3=1:1, 6=32:9
    /// Confirmed working via USB HID testing (value=6 observed for 32:9 mode)
    pub const ASPECT_RATIO: Self = Self(0x2A0);

    /// Night Vision / AI Vision (0x2B0)
    /// Modes: 0=off, 1=normal, 2=strong, 3=strongest, 4=ai
    /// Confirmed working via USB HID testing (value=0 observed for OFF)
    pub const AI_VISION: Self = Self(0x2B0);

    // TODO: OPTIX_SCOPE - Feature Code Unknown
    //
    // OptixScope (magnifying zoom overlay for gaming) exists and IS controllable
    // via USB HID (Windows MSI Gaming Intelligence software can control it), but
    // the feature code has not been identified yet.
    //
    // Testing ruled out (MPG 491CQP, 2024-12-09):
    // - NOT 0x2A0: ASPECT_RATIO is at this code, doesn't change when OptixScope toggles
    // - NOT 0x2A1: Returns error 56006 (not supported)
    // - NOT 0x2A2: Returns error 56006 (not supported)
    // - NOT 0x290: Valid code (value=0) but doesn't correlate with OptixScope state
    // - NOT 0x2C0: Returns error 56006 (not supported)
    // - NOT 0x2D0: Returns error 56006 (not supported)
    //
    // Documentation claimed 0x2A0 with values 0-1 (on/off), 1000-1002 (size),
    // 2000-2002 (aspect ratio), but testing disproved this. The actual code
    // remains to be discovered through systematic scanning or Windows software
    // USB capture analysis.
    //
    // pub const OPTIX_SCOPE: Self = Self(0x???);  // Code TBD

    // ========================================================================
    // Professional Color & Display Settings (0x300-0x3F0)
    // ========================================================================

    /// Professional Color Space (0x300)
    pub const PROFESSIONAL_MODE: Self = Self(0x300);

    /// Eye Care / Blue Light Filter (0x310)
    pub const EYE_CARE: Self = Self(0x310);

    /// Contrast Enhance (0x340)
    pub const CONTRAST_ENHANCE: Self = Self(0x340);

    // ========================================================================
    // Display Settings (0x400-0x4F0)
    // ========================================================================

    /// Brightness (0x400)
    pub const BRIGHTNESS: Self = Self(0x400);

    /// Contrast (0x410)
    pub const CONTRAST: Self = Self(0x410);

    /// Unknown display setting (0x415)
    /// Discovered in scan, returns 1 at factory reset.
    pub const UNKNOWN_415: Self = Self(0x415);

    /// Sharpness (0x420)
    pub const SHARPNESS: Self = Self(0x420);

    /// Color Temperature (0x430)
    pub const COLOR_TEMPERATURE: Self = Self(0x430);

    /// Red Gain (0x431)
    pub const COLOR_R: Self = Self(0x431);

    /// Green Gain (0x432)
    pub const COLOR_G: Self = Self(0x432);

    /// Blue Gain (0x433)
    pub const COLOR_B: Self = Self(0x433);

    /// Unknown color calibration (0x434)
    /// Discovered in scan, returns ASCII "bbb" (0x62 0x62 0x62) at factory reset.
    pub const UNKNOWN_434: Self = Self(0x434);

    /// Unknown display setting (0x490)
    /// Discovered in scan, returns 1 at factory reset.
    pub const UNKNOWN_490: Self = Self(0x490);

    /// Display HDR (0x4A0)
    pub const DISPLAY_HDR: Self = Self(0x4A0);

    // ========================================================================
    // Input Source & PIP/PBP Features (0x500-0x6F0)
    // ========================================================================

    /// Input Source (0x500)
    pub const INPUT_SOURCE: Self = Self(0x500);

    /// Auto Scan (0x510)
    pub const AUTO_SCAN: Self = Self(0x510);

    /// PIP/PBP Mode (0x600)
    pub const PIP_PBP_MODE: Self = Self(0x600);

    /// Unknown PIP/PBP setting (0x610)
    /// Discovered in scan, returns 0 at factory reset.
    pub const UNKNOWN_610: Self = Self(0x610);

    /// PBP Source Assignment (0x611)
    pub const PBP_SOURCE_ASSIGNMENT: Self = Self(0x611);

    /// Unknown PIP/PBP setting (0x612)
    /// Discovered in scan, returns 0 at factory reset.
    pub const UNKNOWN_612: Self = Self(0x612);

    /// PIP Source (0x620)
    pub const PIP_SOURCE: Self = Self(0x620);

    /// PIP Size (0x630)
    pub const PIP_SIZE: Self = Self(0x630);

    /// PIP Location (0x640)
    pub const PIP_LOCATION: Self = Self(0x640);

    /// PBP Split Ratio (0x650)
    pub const PBP_SPLIT: Self = Self(0x650);

    /// Unknown Display Feature (0x660) - Possibly PBP-related
    pub const UNKNOWN_66: Self = Self(0x660);

    /// Audio/Picture Mode Select (0x6D0)
    pub const AUDIO_PICTURE_MODE: Self = Self(0x6D0);

    /// Unknown Display Feature (0x6E0)
    pub const UNKNOWN_6E: Self = Self(0x6E0);

    // ========================================================================
    // OSD Settings (0x800-0x830)
    // ========================================================================

    /// Unknown OSD/system setting (0x800)
    /// Discovered in scan, returns 1 at factory reset.
    pub const UNKNOWN_800: Self = Self(0x800);

    /// OSD Transparency (0x810)
    pub const OSD_TRANSPARENCY: Self = Self(0x810);

    /// OSD Timeout (0x820)
    pub const OSD_TIMEOUT: Self = Self(0x820);

    /// Display Info Overlay (0x830)
    pub const DISPLAY_INFO: Self = Self(0x830);

    // ========================================================================
    // Audio Features (0x850-0x870)
    // ========================================================================

    /// Audio Select (0x850)
    pub const AUDIO_SELECT: Self = Self(0x850);

    /// Mystic Light RGB Control (0x860) - Simple on/off
    pub const MYSTIC_LIGHT: Self = Self(0x860);

    /// Audio Volume (0x870)
    pub const AUDIO_VOLUME: Self = Self(0x870);

    // ========================================================================
    // Power & Connectivity Features (0x880-0x8F0)
    // ========================================================================

    /// Deep Sleep (0x880)
    pub const DEEP_SLEEP: Self = Self(0x880);

    /// HDMI CEC (0x8A0)
    pub const HDMI_CEC: Self = Self(0x8A0);

    /// HDMI 2.1 Features (0x8B0)
    /// Note: Original definition had invalid encoding - value may need verification
    pub const HDMI_21_FEATURES: Self = Self(0x8B0);

    /// Type-C PD Charge (0x8C0)
    /// Note: Distinct from HDMI_CEC
    pub const TYPEC_PD_CHARGE: Self = Self(0x8C0);

    // ========================================================================
    // KVM Features (0x8E0-0x8E3)
    // ========================================================================

    /// KVM Mode (0x8E0)
    /// Values: 0 = Auto, 1 = Upstream, 2 = Type-C
    pub const KVM_MODE: Self = Self(0x8E0);

    /// HDMI 1 KVM Setting (0x8E1)
    pub const HDMI1_KVM: Self = Self(0x8E1);

    /// HDMI 2 KVM Setting (0x8E2)
    pub const HDMI2_KVM: Self = Self(0x8E2);

    /// DisplayPort KVM Setting (0x8E3)
    pub const DP_KVM: Self = Self(0x8E3);

    /// Unknown KVM-area setting (0x8F0)
    /// Discovered in scan, returns 0 at factory reset.
    pub const UNKNOWN_8F0: Self = Self(0x8F0);

    // ========================================================================
    // RGB/LED Features (0x900-0x930)
    // ========================================================================

    /// Mystic Light Mode/Effect (0x900)
    pub const MYSTIC_LIGHT_MODE: Self = Self(0x900);

    /// RGB LED Brightness (0x910)
    pub const RGB_BRIGHTNESS: Self = Self(0x910);

    /// Local Dimming (0x920)
    pub const LOCAL_DIMMING: Self = Self(0x920);

    /// Unknown RGB/HDR Feature (0x930)
    pub const UNKNOWN_93: Self = Self(0x930);

    /// Unknown OLED Feature (0x960) - Causes USB disconnect
    pub const UNKNOWN_96: Self = Self(0x960);

    // ========================================================================
    // OLED Protection Features (0xB00-0xB90)
    // ========================================================================

    /// Pixel Shift (0xB00)
    /// OLED burn-in prevention - shifts image periodically
    pub const PIXEL_SHIFT: Self = Self(0xB00);

    /// Unknown OLED protection (0xB10)
    /// Discovered in scan, returns 1 at factory reset.
    pub const UNKNOWN_B10: Self = Self(0xB10);

    /// Unknown OLED protection (0xB11)
    /// Discovered in scan, returns 1 at factory reset.
    pub const UNKNOWN_B11: Self = Self(0xB11);

    /// Alarm Clock System (0xB20)
    pub const ALARM_CLOCK: Self = Self(0xB20);

    /// Alarm sub-setting (0xB21)
    /// Discovered in scan, returns 0 at factory reset.
    pub const ALARM_B21: Self = Self(0xB21);

    /// Alarm sub-setting (0xB22)
    /// Discovered in scan, returns 0 at factory reset.
    pub const ALARM_B22: Self = Self(0xB22);

    /// Alarm sub-setting (0xB23)
    /// Discovered in scan, returns 3 at factory reset.
    pub const ALARM_B23: Self = Self(0xB23);

    /// Unknown OLED protection (0xB30)
    /// Discovered in scan, returns 0 at factory reset.
    pub const UNKNOWN_B30: Self = Self(0xB30);

    /// Multi Logo Detection Enable (0xB50)
    pub const MULTI_LOGO_DETECTION: Self = Self(0xB50);

    /// Multi Logo Detection Reducing Level (0xB51)
    pub const MULTI_LOGO_REDUCING_LEVEL: Self = Self(0xB51);

    /// Logo Detection (0xB60)
    pub const LOGO_DETECTION: Self = Self(0xB60);

    /// Logo Detection sub-setting (0xB61)
    /// Discovered in scan, returns 0 at factory reset.
    pub const LOGO_B61: Self = Self(0xB61);

    /// Boundary Detection (0xB70)
    pub const BOUNDARY_DETECTION: Self = Self(0xB70);

    /// Boundary Detection sub-setting (0xB71)
    /// Discovered in scan, returns 0 at factory reset.
    pub const BOUNDARY_B71: Self = Self(0xB71);

    /// Taskbar Detection (0xB90)
    pub const TASKBAR_DETECTION: Self = Self(0xB90);
}

impl std::fmt::Debug for FeatureCode {
    fn fmt(&self, f: &mut std::fmt::Formatter<'_>) -> std::fmt::Result {
        write!(f, "FeatureCode(0x{:05X})", self.0)
    }
}

impl std::fmt::Display for FeatureCode {
    fn fmt(&self, f: &mut std::fmt::Formatter<'_>) -> std::fmt::Result {
        write!(f, "0x{:05X}", self.0)
    }
}

impl From<FeatureCode> for u32 {
    fn from(code: FeatureCode) -> u32 {
        code.0
    }
}

impl AsRef<u32> for FeatureCode {
    fn as_ref(&self) -> &u32 {
        &self.0
    }
}

#[cfg(test)]
mod tests {
    use super::*;

    #[test]
    fn test_new() {
        let code = FeatureCode::new(0x400);
        assert_eq!(code.value(), 0x400);
    }

    #[test]
    #[should_panic(expected = "exceeds 20 bits")]
    fn test_new_out_of_range() {
        let _ = FeatureCode::new(0x100000);
    }

    #[test]
    fn test_try_new() {
        assert!(FeatureCode::try_new(0x400).is_some());
        assert!(FeatureCode::try_new(0xFFFFF).is_some());
        assert!(FeatureCode::try_new(0x100000).is_none());
    }

    #[test]
    fn test_encode() {
        assert_eq!(FeatureCode::BRIGHTNESS.encode(), *b"00400");
        assert_eq!(FeatureCode::CONTRAST.encode(), *b"00410");
        assert_eq!(FeatureCode::KVM_MODE.encode(), *b"008>0");
        assert_eq!(FeatureCode::FW_VERSION.encode(), *b"001<0");
        assert_eq!(FeatureCode::AI_VISION.encode(), *b"002;0");
        assert_eq!(FeatureCode::DISPLAY_HDR.encode(), *b"004:0");
    }

    #[test]
    fn test_decode() {
        assert_eq!(
            FeatureCode::decode(b"00400").unwrap(),
            FeatureCode::BRIGHTNESS
        );
        assert_eq!(
            FeatureCode::decode(b"008>0").unwrap(),
            FeatureCode::KVM_MODE
        );
        assert_eq!(
            FeatureCode::decode(b"001<0").unwrap(),
            FeatureCode::FW_VERSION
        );
    }

    #[test]
    fn test_decode_invalid() {
        assert!(FeatureCode::decode(b"ABCDE").is_err());
        assert!(FeatureCode::decode(b"00@00").is_err());
    }

    #[test]
    fn test_roundtrip() {
        let original = 0x8E0;
        let code = FeatureCode::new(original);
        let encoded = code.encode();
        let decoded = FeatureCode::decode(&encoded).unwrap();
        assert_eq!(decoded.value(), original);
    }

    #[test]
    fn test_constants_values() {
        // Verify some key constants have expected values
        assert_eq!(FeatureCode::BRIGHTNESS.value(), 0x400);
        assert_eq!(FeatureCode::CONTRAST.value(), 0x410);
        assert_eq!(FeatureCode::KVM_MODE.value(), 0x8E0);
        assert_eq!(FeatureCode::FW_VERSION.value(), 0x1C0);
        assert_eq!(FeatureCode::AI_VISION.value(), 0x2B0);
        assert_eq!(FeatureCode::PIXEL_SHIFT.value(), 0xB00);
    }

    #[test]
    fn test_display() {
        assert_eq!(format!("{}", FeatureCode::BRIGHTNESS), "0x00400");
        assert_eq!(format!("{}", FeatureCode::KVM_MODE), "0x008E0");
    }

    #[test]
    fn test_eq_and_hash() {
        use std::collections::HashSet;

        let code1 = FeatureCode::BRIGHTNESS;
        let code2 = FeatureCode::new(0x400);
        let code3 = FeatureCode::CONTRAST;

        assert_eq!(code1, code2);
        assert_ne!(code1, code3);

        let mut set = HashSet::new();
        set.insert(code1);
        assert!(set.contains(&code2));
        assert!(!set.contains(&code3));
    }

    #[test]
    fn test_all_hex_digits_encode() {
        // Test encoding all hex digits 0-F
        assert_eq!(FeatureCode::new(0x1234).encode(), *b"01234");
        assert_eq!(FeatureCode::new(0x56789).encode(), *b"56789");
        assert_eq!(FeatureCode::new(0xABCDE).encode(), *b":;<=>");
        assert_eq!(FeatureCode::new(0xF).encode(), *b"0000?");
    }

    #[test]
    fn test_encode_special_chars() {
        // 0xA = ':', 0xB = ';', 0xC = '<', 0xD = '=', 0xE = '>', 0xF = '?'
        assert_eq!(FeatureCode::new(0xA00).encode(), *b"00:00");
        assert_eq!(FeatureCode::new(0xB00).encode(), *b"00;00");
        assert_eq!(FeatureCode::new(0xC00).encode(), *b"00<00");
        assert_eq!(FeatureCode::new(0xD00).encode(), *b"00=00");
        assert_eq!(FeatureCode::new(0xE00).encode(), *b"00>00");
        assert_eq!(FeatureCode::new(0xF00).encode(), *b"00?00");
    }

    #[test]
    fn test_debug_format() {
        assert_eq!(
            format!("{:?}", FeatureCode::BRIGHTNESS),
            "FeatureCode(0x00400)"
        );
        assert_eq!(
            format!("{:?}", FeatureCode::KVM_MODE),
            "FeatureCode(0x008E0)"
        );
    }

    #[test]
    fn test_ord() {
        assert!(FeatureCode::BRIGHTNESS < FeatureCode::CONTRAST);
        assert!(FeatureCode::new(0x100) < FeatureCode::new(0x200));

        let mut codes = vec![
            FeatureCode::KVM_MODE,
            FeatureCode::BRIGHTNESS,
            FeatureCode::CONTRAST,
        ];
        codes.sort();
        assert_eq!(
            codes,
            vec![
                FeatureCode::BRIGHTNESS,
                FeatureCode::CONTRAST,
                FeatureCode::KVM_MODE,
            ]
        );
    }

    #[test]
    fn test_from_trait() {
        let code = FeatureCode::BRIGHTNESS;
        let value: u32 = code.into();
        assert_eq!(value, 0x400);
    }

    #[test]
    fn test_as_ref() {
        let code = FeatureCode::BRIGHTNESS;
        let value_ref: &u32 = code.as_ref();
        assert_eq!(*value_ref, 0x400);

        // Works with generic code expecting AsRef<u32>
        fn accepts_as_ref(x: impl AsRef<u32>) -> u32 {
            *x.as_ref()
        }
        assert_eq!(accepts_as_ref(FeatureCode::KVM_MODE), 0x8E0);
    }
}

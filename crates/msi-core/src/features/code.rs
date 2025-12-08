//! Feature code type and constants

use crate::error::{MonitorError, Result};

/// Feature code (5-byte ASCII-encoded hex)
///
/// MSI uses a custom encoding where hex digits are represented as ASCII:
/// - 0x0-0x9 → '0'-'9' (0x30-0x39)
/// - 0xA-0xF → ':;<=>?' (0x3A-0x3F)
///
/// Example: 0x008E0 → "008>0" (where '>' = 0x3E = 0x0E + 0x30)
#[derive(Debug, Copy, Clone, PartialEq, Eq, Hash)]
pub struct FeatureCode([u8; 5]);

impl FeatureCode {
    /// Create from 5-byte array (const-friendly)
    pub const fn from_bytes(bytes: [u8; 5]) -> Self {
        Self(bytes)
    }

    /// Create from hex value (runtime)
    ///
    /// # Example
    /// ```
    /// # use msi_core::features::FeatureCode;
    /// let code = FeatureCode::from_hex(0x00400).unwrap();
    /// assert_eq!(code.as_str(), "00400");
    /// ```
    pub fn from_hex(hex: u32) -> Result<Self> {
        if hex > 0xFFFFF {
            return Err(MonitorError::ProtocolError(format!(
                "Feature code out of range: 0x{:X}",
                hex
            )));
        }

        let mut bytes = [0u8; 5];
        for (i, byte) in bytes.iter_mut().enumerate() {
            let shift = (4 - i) * 4;
            let digit = ((hex >> shift) & 0xF) as u8;
            *byte = encode_hex_digit(digit);
        }

        Ok(Self(bytes))
    }

    /// Get as byte slice
    pub const fn as_bytes(&self) -> &[u8; 5] {
        &self.0
    }

    /// Get as string slice
    pub fn as_str(&self) -> &str {
        // Safety: Bytes are always valid ASCII from encoding
        unsafe { std::str::from_utf8_unchecked(&self.0) }
    }

    /// Decode to hex value
    ///
    /// # Example
    /// ```
    /// # use msi_core::features::FeatureCode;
    /// let code = FeatureCode::BRIGHTNESS;
    /// assert_eq!(code.to_hex().unwrap(), 0x00400);
    /// ```
    pub fn to_hex(&self) -> Result<u32> {
        let mut result = 0u32;
        for (i, &byte) in self.0.iter().enumerate() {
            let digit = decode_hex_digit(byte)?;
            let shift = (4 - i) * 4;
            result |= (digit as u32) << shift;
        }
        Ok(result)
    }

    // ========================================================================
    // System Information Features (0x10-0x1F)
    // ========================================================================

    /// Model ID (0x10) - Read-only
    pub const MODEL_ID: Self = Self(*b"00100");

    /// UART Controller Version (0x14) - Read-only, Device Identifier (p140)
    ///
    /// Returns UART firmware identifier. Used with DISPLAY_CONTROLLER_ID (0x15/p150)
    /// as a two-part fingerprint to identify specific monitor models.
    /// Format: Raw byte sequence (may include non-ASCII bytes)
    ///
    /// Examples from msigd database:
    /// - "00;" = 0x30 0x30 0x3B (MAG321CURV)
    /// - "00:" = 0x30 0x30 0x3A (MAG321CQR)
    /// - "00\x85" = 0x30 0x30 0x85 (MD272QP)
    ///
    /// MPG 491CQP returns: 0x30 0x30 0x9B (displays as "00" after high-byte filtering)
    pub const UART_VERSION: Self = Self(*b"00140");

    /// Firmware Version (0x1C = 0x1< where < = 0x3C) - Read-only
    pub const FW_VERSION: Self = Self(*b"001<0");

    /// Current Picture Mode (0x12) - Read-only
    pub const CUR_MODE: Self = Self(*b"00120");

    /// Display Controller ID (0x15) - Read-only, Device Identifier (p150)
    ///
    /// Returns display controller board model identifier.
    /// Used with UART_VERSION (0x14/p140) as a two-part fingerprint to identify
    /// specific monitor models in the MSI ecosystem.
    /// Format: ASCII "VXX" code (e.g., "V18", "V43", "V51", "V59")
    ///
    /// Example: MPG 491CQP returns "V59"
    /// NOTE: This is NOT the display refresh rate - query OS for that
    pub const DISPLAY_CONTROLLER_ID: Self = Self(*b"00150");

    /// FreeSync Status (0x16) - Read-only
    pub const FREESYNC_STATUS: Self = Self(*b"00160");

    /// System Information (0x17)
    pub const INFORMATION: Self = Self(*b"00170");

    /// HDR Status (0x19)
    pub const HDR_STATUS: Self = Self(*b"00190");

    // ========================================================================
    // Display Settings (0x20-0x4F)
    // ========================================================================

    /// Gaming Mode (0x20)
    pub const GAMING_MODE: Self = Self(*b"00200");

    /// Black Equalizer (0x21)
    pub const BLACK_EQUALIZER: Self = Self(*b"00210");

    /// Response Time (0x22)
    pub const RESPONSE_TIME: Self = Self(*b"00220");

    /// Motion Blur Free (0x23)
    pub const MOTION_BLUR_FREE: Self = Self(*b"00230");

    /// HDCR - High Dynamic Contrast Ratio (0x24)
    pub const HDCR: Self = Self(*b"00240");

    /// FPS Counter Display Toggle (0x25)
    pub const FPS_COUNTER: Self = Self(*b"00250");

    /// FPS Counter Position (0x251)
    pub const FPS_COUNTER_POSITION: Self = Self(*b"00251");

    /// Game Timer (0x26)
    pub const GAME_TIMER: Self = Self(*b"00260");

    /// Crosshair (0x27)
    pub const CROSSHAIR: Self = Self(*b"00270");

    /// Crosshair Color (0x271)
    pub const CROSSHAIR_COLOR: Self = Self(*b"00271");

    /// Adaptive Sync / FreeSync (0x28)
    pub const ADAPTIVE_SYNC: Self = Self(*b"00280");

    /// OptixScope - Aiming scope overlay (0x2A)
    pub const OPTIX_SCOPE: Self = Self(*b"002A0");

    /// Night Vision / AI Vision (0x2B = 0x2; where ; = 0x3B)
    /// Modes: 0=off, 1=normal, 2=strong, 3=strongest, 4=ai
    pub const AI_VISION: Self = Self(*b"002;0");

    // ========================================================================
    // Professional Color & Display Settings (0x30-0x3F)
    // ========================================================================

    /// Professional Color Space (0x30)
    pub const PROFESSIONAL_MODE: Self = Self(*b"00300");

    /// Eye Care / Blue Light Filter (0x31)
    pub const EYE_CARE: Self = Self(*b"00310");

    /// Contrast Enhance (0x34)
    pub const CONTRAST_ENHANCE: Self = Self(*b"00340");

    // ========================================================================
    // Display Settings (0x40-0x4F)
    // ========================================================================

    /// Brightness (0x40)
    pub const BRIGHTNESS: Self = Self(*b"00400");

    /// Contrast (0x41)
    pub const CONTRAST: Self = Self(*b"00410");

    /// Sharpness (0x42)
    pub const SHARPNESS: Self = Self(*b"00420");

    /// Color Temperature (0x430)
    pub const COLOR_TEMPERATURE: Self = Self(*b"00430");

    /// Red Gain (0x431)
    pub const COLOR_R: Self = Self(*b"00431");

    /// Green Gain (0x432)
    pub const COLOR_G: Self = Self(*b"00432");

    /// Blue Gain (0x433)
    pub const COLOR_B: Self = Self(*b"00433");

    /// Display HDR (0x4A = 0x4: where : = 0x3A)
    pub const DISPLAY_HDR: Self = Self(*b"004:0");

    // ========================================================================
    // Input Source & PIP/PBP Features (0x50-0x6F)
    // ========================================================================

    /// Input Source (0x50)
    pub const INPUT_SOURCE: Self = Self(*b"00500");

    /// Auto Scan (0x51)
    pub const AUTO_SCAN: Self = Self(*b"00510");

    /// PIP/PBP Mode (0x60)
    pub const PIP_PBP_MODE: Self = Self(*b"00600");

    /// PBP Source Assignment (0x61) - Note: uses 0x611 in command
    pub const PBP_SOURCE_ASSIGNMENT: Self = Self(*b"00611");

    /// PIP Source (0x62)
    pub const PIP_SOURCE: Self = Self(*b"00620");

    /// PIP Size (0x63)
    pub const PIP_SIZE: Self = Self(*b"00630");

    /// PIP Location (0x64)
    pub const PIP_LOCATION: Self = Self(*b"00640");

    /// PBP Split Ratio (0x65)
    pub const PBP_SPLIT: Self = Self(*b"00650");

    /// Aspect Ratio (0x2A = 0x2: where : = 0x3A)
    pub const ASPECT_RATIO: Self = Self(*b"002:0");

    /// Unknown Display Feature (0x66) - Possibly PBP-related
    pub const UNKNOWN_66: Self = Self(*b"00660");

    /// Audio/Picture Mode Select (0x6D = 0x6= where = = 0x3D)
    pub const AUDIO_PICTURE_MODE: Self = Self(*b"006=0");

    /// Unknown Display Feature (0x6E = 0x6> where > = 0x3E)
    pub const UNKNOWN_6E: Self = Self(*b"006>0");

    // ========================================================================
    // Power & Connectivity Features (0x80-0x8D)
    // ========================================================================

    /// Display Info Overlay (0x83)
    /// Shows on-screen info panel with: input source, native/physical resolution,
    /// refresh rate, picture mode, HDR/SDR content type, and bit depth
    pub const DISPLAY_INFO: Self = Self(*b"00830");

    /// Deep Sleep (0x88)
    pub const DEEP_SLEEP: Self = Self(*b"00880");

    /// HDMI CEC (0x8A = 0x8: where : = 0x3A)
    pub const HDMI_CEC: Self = Self(*b"008:0");

    /// HDMI 2.1 Features (0x8@ where @ = 0x40 in MSI encoding)
    pub const HDMI_21_FEATURES: Self = Self(*b"008@0");

    /// Type-C PD Charge (0x8A)
    /// USB Type-C Power Delivery charging control
    pub const TYPEC_PD_CHARGE: Self = Self(*b"008A0");

    // ========================================================================
    // OSD Settings (0x81-0x82)
    // ========================================================================

    /// OSD Transparency (0x81)
    pub const OSD_TRANSPARENCY: Self = Self(*b"00810");

    /// OSD Timeout (0x82)
    pub const OSD_TIMEOUT: Self = Self(*b"00820");

    // ========================================================================
    // KVM Features (0x8E0-0x8E3)
    // ========================================================================

    /// KVM Mode (0x8E0 = 0x8>0 where > = 0x3E)
    /// Values: 0 = Auto, 1 = Upstream, 2 = Type-C
    pub const KVM_MODE: Self = Self(*b"008>0");

    /// HDMI 1 KVM Setting (0x8E1 = 0x8>1)
    pub const HDMI1_KVM: Self = Self(*b"008>1");

    /// HDMI 2 KVM Setting (0x8E2 = 0x8>2)
    pub const HDMI2_KVM: Self = Self(*b"008>2");

    /// DisplayPort KVM Setting (0x8E3 = 0x8>3)
    pub const DP_KVM: Self = Self(*b"008>3");

    // ========================================================================
    // Audio Features (0x85-0x87)
    // ========================================================================

    /// Audio Select (0x85)
    pub const AUDIO_SELECT: Self = Self(*b"00850");

    /// Audio Volume (0x87)
    pub const AUDIO_VOLUME: Self = Self(*b"00870");

    // ========================================================================
    // RGB/LED Features (0x86, 0x90-0x93)
    // ========================================================================

    /// Mystic Light RGB Control (0x86) - Simple on/off
    pub const MYSTIC_LIGHT: Self = Self(*b"00860");

    /// Mystic Light Mode/Effect (0x90)
    pub const MYSTIC_LIGHT_MODE: Self = Self(*b"00900");

    /// RGB LED Brightness (0x91)
    pub const RGB_BRIGHTNESS: Self = Self(*b"00910");

    /// Local Dimming (0x92)
    pub const LOCAL_DIMMING: Self = Self(*b"00920");

    /// Unknown RGB/HDR Feature (0x93) - Possibly HDR or dimming related
    pub const UNKNOWN_93: Self = Self(*b"00930");

    // ========================================================================
    // OLED Protection Features (0x900-0x9xx, 0x;x)
    // ========================================================================

    /// Unknown OLED Feature (0x96) - Causes USB disconnect
    pub const UNKNOWN_96: Self = Self(*b"00960");

    /// Pixel Shift (0xB0 = 0x;0 where ; = 0x3B)
    /// OLED burn-in prevention - shifts image periodically
    /// Values: Slow, Normal, Fast
    pub const PIXEL_SHIFT: Self = Self(*b"00;00");

    /// Alarm Clock System (0x;2 where ; = 0x3B) - Multi-timer system
    pub const ALARM_CLOCK: Self = Self(*b"00;20");

    /// Multi Logo Detection Enable (0xB50 = 0x;50 where ; = 0x3B)
    /// OLED protection toggle for detecting multiple static logos
    pub const MULTI_LOGO_DETECTION: Self = Self(*b"00;50");

    /// Multi Logo Detection Reducing Level (0xB51 = 0x;51)
    /// Intensity level for the reducing effect (1 or 2)
    pub const MULTI_LOGO_REDUCING_LEVEL: Self = Self(*b"00;51");

    /// Logo Detection (0x;6 where ; = 0x3B)
    pub const LOGO_DETECTION: Self = Self(*b"00;60");

    /// Boundary Detection (0x;7 where ; = 0x3B)
    pub const BOUNDARY_DETECTION: Self = Self(*b"00;70");

    /// Taskbar Detection (0x;9 where ; = 0x3B)
    pub const TASKBAR_DETECTION: Self = Self(*b"00;90");

    // More features can be added as needed...
}

impl std::fmt::Display for FeatureCode {
    fn fmt(&self, f: &mut std::fmt::Formatter<'_>) -> std::fmt::Result {
        write!(f, "{}", self.as_str())
    }
}

// Helper functions for hex encoding/decoding

/// Encode hex digit to MSI ASCII (hex + 0x30)
const fn encode_hex_digit(digit: u8) -> u8 {
    debug_assert!(digit <= 0xF);
    digit + 0x30
}

/// Decode MSI ASCII to hex digit
fn decode_hex_digit(ascii: u8) -> Result<u8> {
    if (0x30..=0x3F).contains(&ascii) {
        Ok(ascii - 0x30)
    } else {
        Err(MonitorError::ProtocolError(format!(
            "Invalid hex digit: 0x{:02X}",
            ascii
        )))
    }
}

#[cfg(test)]
mod tests {
    use super::*;

    #[test]
    fn test_from_hex() {
        let code = FeatureCode::from_hex(0x00400).unwrap();
        assert_eq!(code.as_str(), "00400");
    }

    #[test]
    fn test_from_hex_special_chars() {
        // 0x8E0 = "008>0" where > = 0x3E = 0x0E + 0x30
        let code = FeatureCode::from_hex(0x008E0).unwrap();
        assert_eq!(code.as_str(), "008>0");
        assert_eq!(code, FeatureCode::KVM_MODE);
    }

    #[test]
    fn test_to_hex() {
        assert_eq!(FeatureCode::BRIGHTNESS.to_hex().unwrap(), 0x00400);
        assert_eq!(FeatureCode::KVM_MODE.to_hex().unwrap(), 0x008E0);
    }

    #[test]
    fn test_roundtrip() {
        let original = 0x001C0;
        let code = FeatureCode::from_hex(original).unwrap();
        assert_eq!(code.to_hex().unwrap(), original);
    }

    #[test]
    fn test_constants() {
        assert_eq!(FeatureCode::BRIGHTNESS.as_str(), "00400");
        assert_eq!(FeatureCode::CONTRAST.as_str(), "00410");
        assert_eq!(FeatureCode::KVM_MODE.as_str(), "008>0");
        assert_eq!(FeatureCode::FW_VERSION.as_str(), "001<0");
    }

    #[test]
    fn test_from_hex_out_of_range() {
        // Maximum valid is 0xFFFFF (5 hex digits)
        assert!(FeatureCode::from_hex(0xFFFFF).is_ok());

        // Out of range
        let err = FeatureCode::from_hex(0x100000).unwrap_err();
        assert!(matches!(err, crate::error::MonitorError::ProtocolError(_)));
    }

    #[test]
    fn test_to_hex_invalid_ascii() {
        // Create a code with invalid bytes (outside 0x30-0x3F range)
        let invalid_code = FeatureCode::from_bytes([0x00, 0x30, 0x30, 0x30, 0x30]);
        let err = invalid_code.to_hex().unwrap_err();
        assert!(matches!(err, crate::error::MonitorError::ProtocolError(_)));

        // Another invalid case - byte above 0x3F
        let invalid_code2 = FeatureCode::from_bytes([0x40, 0x30, 0x30, 0x30, 0x30]);
        let err2 = invalid_code2.to_hex().unwrap_err();
        assert!(matches!(err2, crate::error::MonitorError::ProtocolError(_)));
    }

    #[test]
    fn test_display() {
        assert_eq!(format!("{}", FeatureCode::BRIGHTNESS), "00400");
        assert_eq!(format!("{}", FeatureCode::KVM_MODE), "008>0");
    }

    #[test]
    fn test_as_bytes() {
        let code = FeatureCode::BRIGHTNESS;
        assert_eq!(code.as_bytes(), b"00400");

        let kvm = FeatureCode::KVM_MODE;
        assert_eq!(kvm.as_bytes(), b"008>0");
    }

    #[test]
    fn test_from_bytes() {
        let code = FeatureCode::from_bytes(*b"00400");
        assert_eq!(code, FeatureCode::BRIGHTNESS);
    }

    #[test]
    fn test_all_hex_digits() {
        // Test encoding all hex digits 0-F
        // 0x01234 should produce "01234"
        let code = FeatureCode::from_hex(0x01234).unwrap();
        assert_eq!(code.as_str(), "01234");

        // 0x56789 should produce "56789"
        let code2 = FeatureCode::from_hex(0x56789).unwrap();
        assert_eq!(code2.as_str(), "56789");

        // 0xABCDE should produce ":;<=>?" (0x3A-0x3E)
        let code3 = FeatureCode::from_hex(0xABCDE).unwrap();
        assert_eq!(code3.as_str(), ":;<=>");

        // 0x0000F should produce "0000?" (0x3F = 0x0F + 0x30)
        let code4 = FeatureCode::from_hex(0x0000F).unwrap();
        assert_eq!(code4.as_str(), "0000?");
    }

    #[test]
    fn test_eq_and_hash() {
        use std::collections::HashSet;

        let code1 = FeatureCode::BRIGHTNESS;
        let code2 = FeatureCode::from_hex(0x00400).unwrap();
        let code3 = FeatureCode::CONTRAST;

        // Equality
        assert_eq!(code1, code2);
        assert_ne!(code1, code3);

        // Hash (can be used in HashSet/HashMap)
        let mut set = HashSet::new();
        set.insert(code1);
        assert!(set.contains(&code2));
        assert!(!set.contains(&code3));
    }
}

#!/bin/bash
# Test potential KVM mode control codes
# Based on JSON CmdType values and common patterns

echo "Testing potential KVM mode control codes..."
echo "=========================================="
echo ""
echo "Note: Watch your monitor during these tests!"
echo "Press Ctrl+C to abort"
echo ""
read -p "Press Enter to begin testing..."

# Codes from JSON (might be write-only)
test_codes=(
    "0x5C:0"   # CmdType 92 (Autoscan) - try value 0 (manual)
    "0x5C:1"   # CmdType 92 (Autoscan) - try value 1 (auto)
    "0x69:0"   # CmdType 105 (KVM)
    "0x69:1"   # CmdType 105 (KVM)
    "0x69:2"   # CmdType 105 (KVM)
    "0x83:0"   # CmdType 131 (HDMI1KVMSetting)
    "0x84:0"   # CmdType 132 (HDMI2KVMSetting)  
    "0x85:0"   # CmdType 133 (DPKVMSetting)
    "0x86:0"   # CmdType 134 (TypeCKVMSetting)
    "0x87:1"   # CmdType 135 (KVMSettingChanged) - flag
)

for test in "${test_codes[@]}"; do
    code="${test%:*}"
    value="${test#*:}"
    
    echo ""
    echo "Testing: ddcutil setvcp $code $value"
    if ddcutil setvcp $code $value 2>&1 | grep -q "succeeded\|Verification succeeded"; then
        echo "✓ Write succeeded!"
        read -p "Did KVM mode change? (y/n): " response
        if [ "$response" = "y" ]; then
            echo ""
            echo "!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!"
            echo "FOUND IT! Code $code value $value works!"
            echo "!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!"
            exit 0
        fi
    else
        echo "✗ Write failed or unsupported"
    fi
    
    sleep 0.5
done

echo ""
echo "Test complete. No working codes found."

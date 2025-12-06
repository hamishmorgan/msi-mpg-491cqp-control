#!/bin/bash
# Systematically test ALL vendor VCP codes (0xE0-0xFF) with KVM-related values

echo "Testing all vendor VCP codes for KVM control"
echo "=============================================="
echo ""
echo "Testing values:"
echo "  0 = might be Auto mode"
echo "  1 = might be Upstream mode"
echo "  2 = might be Type-C mode"
echo ""
echo "Watch your monitor's OSD for any changes!"
echo ""

# Test each vendor code (224-255 in decimal = 0xE0-0xFF)
for code in {224..255}; do
    printf "\nTesting VCP 0x%02X (%d)...\n" $code $code

    # Try values 0, 1, 2 (KVM modes)
    for value in 0 1 2; do
        printf "  Setting to %d: " $value
        if ddcutil setvcp $code $value 2>&1 | grep -q "succeeded\|Verification succeeded"; then
            echo "✓ Write succeeded!"
            read -p "    Did KVM mode change? (y/n): " response
            if [ "$response" = "y" ]; then
                echo ""
                echo "!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!"
                echo "FOUND IT! VCP $code value $value"
                echo "!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!"
                exit 0
            fi
        else
            echo "✗ Unsupported or failed"
        fi
        sleep 0.3
    done
done

echo ""
echo "Test complete. No working VCP code found in vendor range."

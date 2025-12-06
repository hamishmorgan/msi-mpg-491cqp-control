#!/bin/bash
# Test writing to vendor VCP codes to see if any control KVM mode

echo "Testing vendor VCP code writes for KVM control"
echo "Current KVM should be in Auto mode"
echo ""

read -p "Current input (for reference): " current_input
echo "Current input: $current_input"

echo ""
echo "Testing VCP 0xE6..."
echo "Current value:"
ddcutil getvcp 0xe6

echo "Trying to write 0x01..."
ddcutil setvcp 0xe6 0x01
sleep 1
ddcutil getvcp 0xe6

echo "Trying to write 0x02..."
ddcutil setvcp 0xe6 0x02
sleep 1
ddcutil getvcp 0xe6

echo "Trying to write 0x00..."
ddcutil setvcp 0xe6 0x00
sleep 1
ddcutil getvcp 0xe6

echo ""
read -p "Did KVM mode change? (y/n): " response
if [ "$response" = "y" ]; then
    echo "SUCCESS! VCP 0xE6 controls KVM mode!"
    exit 0
fi

echo ""
echo "Testing VCP 0xF1..."
echo "Current value:"
ddcutil getvcp 0xf1

for val in 0x01 0x02 0x03 0x00; do
    echo "Trying to write $val..."
    ddcutil setvcp 0xf1 $val
    sleep 1
    ddcutil getvcp 0xf1
done

echo ""
read -p "Did KVM mode change? (y/n): " response
if [ "$response" = "y" ]; then
    echo "SUCCESS! VCP 0xF1 controls KVM mode!"
    exit 0
fi

echo ""
echo "Testing other vendor codes (0xF4, 0xFE, 0xFF)..."
echo "Try manually: ddcutil setvcp 0xf4 <value>"

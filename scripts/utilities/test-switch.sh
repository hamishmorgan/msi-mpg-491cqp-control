#!/bin/bash
# Test script for MSI MPG 491CQP input switching

echo "Current input:"
ddcutil getvcp 60

echo -e "\nAvailable inputs:"
echo "  0x0f - DisplayPort-1"
echo "  0x10 - DisplayPort-2"
echo "  0x11 - HDMI-1"
echo "  0x12 - HDMI-2"

if [ $# -eq 0 ]; then
    echo -e "\nUsage: $0 <input_code>"
    echo "Example: $0 0x12  # Switch to HDMI-2"
    exit 1
fi

INPUT=$1
echo -e "\nSwitching to input $INPUT..."
ddcutil setvcp 60 $INPUT

sleep 2
echo -e "\nNew input:"
ddcutil getvcp 60

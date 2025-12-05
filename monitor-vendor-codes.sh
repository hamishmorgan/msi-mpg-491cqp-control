#!/bin/bash
# Monitor manufacturer-specific VCP codes for changes
# Useful for observing state changes during KVM operations

VENDOR_CODES="e6 f1 f4 fe ff"

echo "Monitoring vendor-specific VCP codes..."
echo "Press Ctrl+C to stop"
echo ""

while true; do
    clear
    date
    echo "======================================"

    for code in $VENDOR_CODES; do
        result=$(ddcutil getvcp 0x$code 2>&1 | grep "VCP code")
        echo "$result"
    done

    echo ""
    echo "Current input:"
    ddcutil getvcp 0x60 2>&1 | grep "VCP code"

    sleep 2
done

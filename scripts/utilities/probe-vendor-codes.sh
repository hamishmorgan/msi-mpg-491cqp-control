#!/bin/bash
# Probe manufacturer-specific VCP codes
# Common ranges: 0xE0-0xFF (manufacturer-specific)

echo "Probing manufacturer-specific VCP codes (0xE0-0xFF)..."
echo "=================================================="

for code in $(seq 224 255); do
    hex=$(printf "0x%02x" $code)
    result=$(ddcutil getvcp $hex 2>&1)

    if [[ $result != *"DDC data not found"* ]] && [[ $result != *"Invalid"* ]]; then
        echo "$hex: $result"
    fi
done

echo -e "\n\nProbing other potential vendor codes (0xA0-0xDF)..."
echo "==================================================="

for code in $(seq 160 223); do
    hex=$(printf "0x%02x" $code)
    result=$(ddcutil getvcp $hex 2>&1)

    if [[ $result != *"DDC data not found"* ]] && [[ $result != *"Invalid"* ]]; then
        echo "$hex: $result"
    fi
done

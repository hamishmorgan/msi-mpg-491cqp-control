#!/bin/bash
# Continuous monitoring of VCP codes to reverse engineer KVM functionality
# Polls input source and vendor codes every second

CODES="60 e6 f1 f4 fe ff"
PREV_VALUES=()
INTERVAL=1

# Colors for highlighting changes
RED='\033[0;31m'
GREEN='\033[0;32m'
YELLOW='\033[1;33m'
NC='\033[0m' # No Color

echo "Monitoring VCP codes for changes..."
echo "Switch monitor modes manually to observe which codes change"
echo "Press Ctrl+C to stop"
echo ""

# Initialize previous values
for code in $CODES; do
    PREV_VALUES[$((16#$code))]=""
done

iteration=0
while true; do
    clear
    echo "=================================="
    date "+%Y-%m-%d %H:%M:%S"
    echo "Iteration: $iteration"
    echo "=================================="
    echo ""

    changes_detected=false

    for code in $CODES; do
        code_decimal=$((16#$code))
        result=$(ddcutil getvcp 0x$code 2>&1)

        # Extract the value portion
        if [[ $result =~ VCP\ code\ 0x[0-9a-f]+\ \(([^)]+)\):(.*) ]]; then
            name="${BASH_REMATCH[1]}"
            value="${BASH_REMATCH[2]}"
            value=$(echo "$value" | xargs) # Trim whitespace

            # Check if value changed
            prev="${PREV_VALUES[$code_decimal]}"
            if [ -n "$prev" ] && [ "$prev" != "$value" ]; then
                echo -e "${YELLOW}0x$code${NC} ($name): ${RED}$value${NC}"
                echo -e "       ${GREEN}Previous: $prev${NC}"
                changes_detected=true
            else
                echo -e "0x$code ($name): $value"
            fi

            # Store current value
            PREV_VALUES[$code_decimal]="$value"
        else
            echo "0x$code: Error reading"
        fi
    done

    if [ "$changes_detected" = true ]; then
        echo ""
        echo -e "${YELLOW}*** CHANGES DETECTED ***${NC}"
    fi

    ((iteration++))
    sleep $INTERVAL
done

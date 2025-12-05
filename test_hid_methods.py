#!/usr/bin/env python3
"""
Test different HID communication methods to find the right one
"""

import hid
import time

VENDOR_ID = 0x1462
PRODUCT_ID = 0x3fa4

def test_method_1_output_report_with_id(device):
    """Method 1: Output report with Report ID (what we tried)"""
    print("\n=== Method 1: write() with Report ID ===")
    cmd = b'5b008>0001\r'  # Set Upstream mode
    report = bytearray(65)
    report[0] = 0  # Report ID
    report[1:1+len(cmd)] = cmd
    try:
        result = device.write(bytes(report))
        print(f"Bytes written: {result}")
        return True
    except Exception as e:
        print(f"Error: {e}")
        return False

def test_method_2_output_report_no_id(device):
    """Method 2: Output report without Report ID"""
    print("\n=== Method 2: write() without Report ID (64 bytes) ===")
    cmd = b'5b008>0001\r'
    report = bytearray(64)
    report[0:len(cmd)] = cmd
    try:
        result = device.write(bytes(report))
        print(f"Bytes written: {result}")
        return True
    except Exception as e:
        print(f"Error: {e}")
        return False

def test_method_3_feature_report(device):
    """Method 3: Feature report"""
    print("\n=== Method 3: send_feature_report() ===")
    cmd = b'5b008>0001\r'
    report = bytearray(65)
    report[0] = 0  # Report ID
    report[1:1+len(cmd)] = cmd
    try:
        result = device.send_feature_report(bytes(report))
        print(f"Bytes sent: {result}")
        return True
    except Exception as e:
        print(f"Error: {e}")
        return False

def test_method_4_feature_no_id(device):
    """Method 4: Feature report without ID"""
    print("\n=== Method 4: send_feature_report() without ID (64 bytes) ===")
    cmd = b'5b008>0001\r'
    report = bytearray(64)
    report[0:len(cmd)] = cmd
    try:
        result = device.send_feature_report(bytes(report))
        print(f"Bytes sent: {result}")
        return True
    except Exception as e:
        print(f"Error: {e}")
        return False

def test_method_5_different_report_ids(device):
    """Method 5: Try different report IDs"""
    print("\n=== Method 5: Trying different Report IDs ===")
    cmd = b'5b008>0001\r'

    for report_id in [0, 1, 2, 3, 5, 0x5b]:
        print(f"  Report ID {report_id} (0x{report_id:02x})...")
        report = bytearray(65)
        report[0] = report_id
        report[1:1+len(cmd)] = cmd
        try:
            result = device.write(bytes(report))
            print(f"    ✓ Sent {result} bytes")
            time.sleep(0.2)
        except Exception as e:
            print(f"    ✗ Error: {e}")

def main():
    print("MSI Monitor HID Method Testing")
    print("=" * 60)

    device = hid.device()

    try:
        device.open(VENDOR_ID, PRODUCT_ID)
        print(f"✓ Device opened: {device.get_product_string()}")

        print("\n" + "="*60)
        print("Testing different HID communication methods")
        print("Watch your monitor's OSD for any changes!")
        print("="*60)

        # Try each method
        test_method_1_output_report_with_id(device)
        time.sleep(1)

        test_method_2_output_report_no_id(device)
        time.sleep(1)

        test_method_3_feature_report(device)
        time.sleep(1)

        test_method_4_feature_no_id(device)
        time.sleep(1)

        test_method_5_different_report_ids(device)

        print("\n" + "="*60)
        print("Testing complete!")
        print("Did any method cause the KVM mode to change?")

    except IOError as e:
        print(f"✗ Could not open device: {e}")
        return 1
    finally:
        device.close()

    return 0

if __name__ == "__main__":
    exit(main())

import cv2
import os
import sys
from camera_feed import open_camera
from mask import detect_mask
from udp_utils import create_sender, send_data

UDP_PORT = 5055

# --- File Paths ---
SAVE_DIR = "C:/Temp/MaskOutput"
FRAME_PATH = os.path.join(SAVE_DIR, "frame.png")
MASK_PATH = os.path.join(SAVE_DIR, "mask.png")

def main():
    # Read camera index from command-line argument, default to 0
    camera_index = int(sys.argv[1]) if len(sys.argv) > 1 else 0

    # Set up UDP sender and ensure output directory exists
    sock, ip, port = create_sender(UDP_PORT)
    os.makedirs(SAVE_DIR, exist_ok=True)

    # Open the camera at the specified index
    cap = open_camera(camera_index, width=1920, height=1080)

    # Warm up the camera to allow exposure and white balance to stabilise
    for i in range (10):
        ret, frame = cap.read()

    # Capture a single frame to use as the reference mask
    ret, initial_frame = cap.read()
    if not ret or initial_frame is None:
        return
    
    # Apply blur to reduce noise and improve mask detection stability
    blurred = cv2.GaussianBlur(initial_frame, (9, 9), 0)
    blurred = cv2.medianBlur(blurred, 7)

    # Detect the play area mask from the blurred frame
    park_mask = detect_mask(blurred)

    # Save the detected mask and original frame to disk for Unity to load
    cv2.imwrite(MASK_PATH, park_mask)
    cv2.imwrite(FRAME_PATH, initial_frame)

    # Notify Unity that the mask is ready
    send_data(sock, ip, port, {
        "type": "mask_ready"
    })

    cap.release()

if __name__ == "__main__":
    main()
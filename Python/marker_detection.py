import cv2
import cv2.aruco as aruco
import numpy as np
import time
import itertools
import math
import sys
from camera_feed import open_camera
from udp_utils import create_sender, send_data

UDP_PORT = 5056

# Global tracker for assigning unique instance IDs to detected markers
next_instance_id = itertools.count()
tracked = {}

def get_key(marker_id, x, y):
    # Generate a spatial grid key to distinguish multiple instances of the same marker type
    grid_x = x // 150
    grid_y = y // 150
    return f"{marker_id}_{grid_x}_{grid_y}"

def main():
    # Read camera index from command-line argument, default to 0
    camera_index = int(sys.argv[1]) if len(sys.argv) > 1 else 0

    # Set up UDP sender
    sock, ip, port = create_sender(UDP_PORT)

    # Open the camera and load the ArUco dictionary and detector parameters
    cap = open_camera(camera_index, width=1920, height=1080)
    dictionary = aruco.getPredefinedDictionary(aruco.DICT_5X5_1000)
    parameters = aruco.DetectorParameters()

    # Warm up the camera to allow exposure and white balance to stabilise
    for i in range (10):
        ret, frame = cap.read()

    # Main detection loop
    while True:
        ret, frame = cap.read()
        if not ret or frame is None:
            break

        # Convert frame to grayscale for ArUco detection
        gray = cv2.cvtColor(frame, cv2.COLOR_BGR2GRAY)

        # Detect ArUco markers in the current frame
        corners, ids, _ = aruco.detectMarkers(gray, dictionary, parameters=parameters)

        markers_data = []
        current_keys = set()

        if ids is not None:
            for i, c in enumerate(corners):
                c = c[0]

                # Calculate the centre position of the marker
                center_x = int(np.mean(c[:, 0]))
                center_y = int(np.mean(c[:, 1]))

                # Calculate the 2D rotation angle of the marker
                dx = c[1][0] - c[0][0]
                dy = c[1][1] - c[0][1]
                angle = math.degrees(math.atan2(dy, dx))

                marker_type = int(ids[i][0])
                key = get_key(marker_type, center_x, center_y)
                current_keys.add(key)

                # Assign a new instance ID if this marker has not been seen before
                if key not in tracked:
                    tracked[key] = next(next_instance_id)
                
                instance_id = tracked[key]

                markers_data.append({
                    "type_id": marker_type,
                    "instance_id": instance_id,
                    "x": center_x,
                    "y": center_y,
                    "angle": angle
                })

        # Send all currently detected markers to Unity via UDP
        send_data(sock, ip, port, {
            "type": "markers",
            "data": markers_data
        })

        # Remove markers that are no longer visible in the current frame
        to_remove = []
        for k in tracked.keys():
            if k not in current_keys:
                to_remove.append(k)
        
        for k in to_remove:
            del tracked[k]
        
        # Short delay to avoid flooding the UDP channel
        time.sleep(0.03)

    cap.release()

if __name__ == "__main__":
    main()
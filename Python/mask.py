import cv2
import numpy as np

def detect_mask(frame):
    # Convert the frame to HSV colour space for colour-based detection
    hsv = cv2.cvtColor(frame, cv2.COLOR_BGR2HSV)

    # Define HSV range for white (low saturation, high brightness)
    lower_hsv = np.array([0, 0, 180])
    upper_hsv = np.array([180, 60, 255])

    # Create a binary mask where white pixels are included
    mask = cv2.inRange(hsv, lower_hsv, upper_hsv)

    # Apply morphological operations to remove noise and fill gaps
    kernel = np.ones((5, 5), np.uint8)
    mask = cv2.morphologyEx(mask, cv2.MORPH_CLOSE, kernel)
    mask = cv2.morphologyEx(mask, cv2.MORPH_OPEN, kernel)

    # Find external contours in the cleaned mask
    contours, _ = cv2.findContours(mask, cv2.RETR_EXTERNAL, cv2.CHAIN_APPROX_SIMPLE)

    # Draw the largest contour as a filled mask to isolate the play area
    final_mask = np.zeros_like(mask)
    if contours:
        largest_contour = max(contours, key=cv2.contourArea)
        cv2.drawContours(final_mask, [largest_contour], -1, 255, -1)
    
    return final_mask
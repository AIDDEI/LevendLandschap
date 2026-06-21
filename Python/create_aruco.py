import cv2
import cv2.aruco as aruco
import os

def generate_marker(marker_id=0, dictionary_type=aruco.DICT_5X5_1000):
    # Marker size in pixels, sized for approximately 3 cm when printed
    size = 60

    # Load the specified ArUco dictionary
    dictionary = aruco.getPredefinedDictionary(dictionary_type)

    # Generate the marker image for the given ID
    marker_image = aruco.generateImageMarker(dictionary, marker_id, size)

    # Add a white border of 25% of the marker size on each side
    border_size = int(size * 0.25)
    marker_with_border = cv2.copyMakeBorder(
        marker_image,
        border_size,
        border_size,
        border_size,
        border_size,
        cv2.BORDER_CONSTANT,
        value=255
    )

    return marker_with_border

def save_marker(marker_image, folder="markers", filename="marker.png"):
    # Create the output folder if it does not exist and save the marker image
    os.makedirs(folder, exist_ok=True)
    filepath = os.path.join(folder, filename)
    cv2.imwrite(filepath, marker_image)
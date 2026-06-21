import cv2

def open_camera(source=0, width=1920, height=1080):
    # Open the camera at the given source index or path
    cap = cv2.VideoCapture(source)
    cap.set(cv2.CAP_PROP_FRAME_WIDTH, width)
    cap.set(cv2.CAP_PROP_FRAME_HEIGHT, height)

    # Raise an error if the camera could not be opened
    if not cap.isOpened():
        raise Exception(f"Cannot open camera: {source}")
    
    # Read the actual resolution set by the camera (may differ from requested)
    actual_width = int(cap.get(cv2.CAP_PROP_FRAME_WIDTH))
    actual_height = int(cap.get(cv2.CAP_PROP_FRAME_HEIGHT))

    return cap
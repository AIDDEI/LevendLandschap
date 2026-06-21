from create_aruco import generate_marker, save_marker

output_folder = "markers"

# Generate and save 25 ArUco markers (IDs 0 through 24)
for marker_id in range(25):
    marker = generate_marker(marker_id=marker_id)
    filename = f"marker{marker_id}.png"
    save_marker(marker, folder=output_folder, filename=filename)
# Renders SVGs to PNGs with Godot's own SVG renderer, for Tools/Icon/MakeIcon.cs (#4777).
# Run: godot --headless --script Tools/Icon/rasterize.gd -- <jobs.json>
# Each job: {"svg": path, "png": path, "size": pixels, "scale": scale}. Quits 1 at the first failure.
extends SceneTree


func _init() -> void:
	quit(_run())


func _run() -> int:
	var args := OS.get_cmdline_user_args()
	if args.size() != 1:
		printerr("rasterize.gd: expected one argument, the jobs file, got %s" % [args])
		return 1
	var jobs = JSON.parse_string(FileAccess.get_file_as_string(args[0]))
	if typeof(jobs) != TYPE_ARRAY:
		printerr("rasterize.gd: %s is not a JSON array of jobs" % args[0])
		return 1
	for job in jobs:
		var text := FileAccess.get_file_as_string(job["svg"])
		if text.is_empty():
			printerr("rasterize.gd: could not read %s" % job["svg"])
			return 1
		var image := Image.new()
		var error := image.load_svg_from_string(text, job["scale"])
		if error != OK:
			printerr("rasterize.gd: %s did not render: %s" % [job["svg"], error_string(error)])
			return 1
		var size := int(job["size"])
		if image.get_width() != size or image.get_height() != size:
			printerr("rasterize.gd: %s rendered %dx%d, not %d square" % [job["svg"], image.get_width(), image.get_height(), size])
			return 1
		error = image.save_png(job["png"])
		if error != OK:
			printerr("rasterize.gd: could not write %s: %s" % [job["png"], error_string(error)])
			return 1
	return 0

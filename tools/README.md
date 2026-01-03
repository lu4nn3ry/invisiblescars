# Tools Directory

This directory contains scripts and configuration files for setting up and building the InvisibleScars project.

## Files

- `auto_setup_unity.py`: Automated script to convert Ren'Py story to Unity assets and set up the project (no Unity Editor needed)
- `convert_story.py`: Script to parse Ren'Py .rpy files and convert them to JSON format
- `build_linux.sh`: Shell script to build the Unity project for Linux
- `project.json`: Ren'Py project configuration (for reference)

## Usage

### Setup Project
```bash
python3 tools/auto_setup_unity.py
```

### Convert Story Manually
```bash
python3 tools/convert_story.py
```

### Build for Linux
```bash
./tools/build_linux.sh
```

Note: Ensure Unity 2022.3+ is installed for building.
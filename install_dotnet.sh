#!/bin/bash
# This script installs the .NET 8.0 SDK on Debian-based Linux distributions.
# It is idempotent and will not reinstall if the SDK is already present.

# Exit immediately if a command exits with a non-zero status.
set -e

# Check if .NET 8 SDK is already installed
if command -v dotnet &> /dev/null && dotnet --list-sdks | grep -q "8.0."; then
    echo ".NET 8 SDK is already installed."
    exit 0
fi

echo "Installing .NET 8 SDK..."

# Update package lists and install dependencies for adding repositories
apt-get update
apt-get install -y wget software-properties-common

# Get OS version info
source /etc/os-release

# Download and install the Microsoft signing key and repository
wget "https://packages.microsoft.com/config/${ID}/${VERSION_ID}/packages-microsoft-prod.deb" -O packages-microsoft-prod.deb
dpkg -i packages-microsoft-prod.deb
rm packages-microsoft-prod.deb

# Update the package list to include the Microsoft repository
apt-get update

# Install the .NET 8.0 SDK
apt-get install -y dotnet-sdk-8.0

echo ".NET 8.0 SDK installation script finished."

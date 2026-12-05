#!/usr/bin/env bash
# Packs ShellyRpc into a local NuGet  Every run gets a new prerelease version
# (<Version>-local.<n>), because NuGet caches each version once and never reloads it.

set -euo pipefail
shopt -s nullglob

readonly package_id="ShellyRpc"
readonly source_name="local-feed"
readonly feed_directory="${SHELLY_RPC_LOCAL_FEED:-${HOME}/.nuget/local-feed}"

script_directory="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
readonly script_directory
readonly project_file="${script_directory}/../ShellyRpc/ShellyRpc.csproj"

ensure_source()
{
	if dotnet nuget list source --format short | grep --fixed-strings --quiet "${feed_directory}"
	then
		return
	fi

	echo "Registering ${feed_directory} as NuGet source '${source_name}'"
	dotnet nuget add source "${feed_directory}" \
		--name "${source_name}"
}

next_version()
{
	local base_version="$1"
	local highest_counter=0
	local package_file
	local counter

	for package_file in "${feed_directory}/${package_id}.${base_version}-local."*.nupkg
	do
		counter="${package_file##*-local.}"
		counter="${counter%.nupkg}"

		if [[ "${counter}" =~ ^[0-9]+$ ]]
		then
			if (( counter > highest_counter ))
			then
				highest_counter="${counter}"
			fi
		fi
	done

	echo "${base_version}-local.$(( highest_counter + 1 ))"
}

main()
{
	if ! command -v dotnet > /dev/null
	then
		echo "dotnet was not found in PATH" >&2
		exit 1
	fi

	if [[ ! -f "${project_file}" ]]
	then
		echo "Project file not found: ${project_file}" >&2
		exit 1
	fi

	local base_version
	base_version="$(dotnet msbuild "${project_file}" --getProperty:Version)"

	if [[ -z "${base_version}" ]]
	then
		echo "Could not read <Version> from ${project_file}" >&2
		exit 1
	fi

	mkdir --parents "${feed_directory}"
	ensure_source

	local package_version
	package_version="$(next_version "${base_version}")"

	echo "Packing ${package_id} ${package_version} into ${feed_directory}"
	dotnet pack "${project_file}" \
		--configuration Release \
		--property:Version="${package_version}" \
		--output "${feed_directory}"

	echo
	echo "Reference it with:"
	echo "  <PackageReference Include=\"${package_id}\" Version=\"${base_version}-local.*\" />"
}

main "$@"

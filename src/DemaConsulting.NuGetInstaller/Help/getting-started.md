---
title: Getting started
summary: Install the tool, list your packages, and install them into a folder.
aliases:
  - start
  - quickstart
  - examples
  - install
tags:
  - tutorial
order: 1
see-also:
  - command-line
  - packages-config
  - package-sources
examples:
  - name: install-local
    kind: snippet
    language: shell
    save-as: install-local.sh
    description: Add the tool to the tool manifest of a repository.
    content: |
      dotnet new tool-manifest
      dotnet tool install --local DemaConsulting.NuGetInstaller
  - name: ci-steps
    kind: snippet
    language: yaml
    save-as: ci-steps.yaml
    description: GitHub Actions steps that set up .NET and install the listed packages.
    content: |
      - name: Check out the repository
        uses: actions/checkout@v4
      - name: Set up .NET 10
        uses: actions/setup-dotnet@v4
        with:
          dotnet-version: 10.x
      - name: Restore the local .NET tools
        run: dotnet tool restore
      - name: Install the NuGet packages
        run: dotnet {{tool}} packages.config -o packages
  - name: version
    kind: command
    language: shell
    description: Print the version and exit.
    content: '{{tool}} --version'
  - name: validate
    kind: snippet
    language: shell
    save-as: validate.sh
    description: Run the built-in self-tests; they need nuget.org.
    content: |
      {{tool}} --validate
  - name: first
    kind: source
    language: xml
    save-as: packages.config
    description: A packages.config file that lists one package.
    content: |
      <?xml version="1.0" encoding="utf-8"?>
      <packages>
        <package id="Example.Tools" version="2.0.0" />
      </packages>
  - name: install
    kind: command
    language: shell
    description: Install the listed packages into the folder packages.
    content: '{{tool}} packages.config -o packages'
    expect: 'Installed Example.Tools 2.0.0'
  - name: topic
    kind: command
    language: shell
    description: Print a help topic, here the packages.config file.
    content: '{{tool}} help packages-config'
    expect: 'targetFramework'
---
{{tool}} installs the NuGet packages that a packages.config file lists into a folder, as `nuget.exe install` does.

1. Install it in your repository as a local tool (needs the .NET 10 SDK or later). A local tool runs as
   `dotnet {{tool}}`, as in every command below:

   ```shell
   dotnet new tool-manifest
   dotnet tool install --local DemaConsulting.NuGetInstaller
   ```

2. Check it. The first command prints the version; the second runs the built-in self-tests, which download a
   package from nuget.org (more in [[self-validation]]):

   ```shell
   dotnet {{tool}} --version
   dotnet {{tool}} --validate
   ```

3. Write a packages.config file with one `package` element for each package, each with its exact version (full
   file: [[#first]]; more in [[packages-config]]).

4. Install the listed packages into the folder packages (more in [[output-folders]]):

   ```shell
   dotnet {{tool}} packages.config -o packages
   ```

   The packages come from the sources of your nuget.config files, normally nuget.org (more in
   [[package-sources]]).

The other topics write commands as `{{tool}} ...`, the global form; with a local tool, start them with
`dotnet {{tool}}`. Print a topic with `dotnet {{tool}} help TOPIC`, find one with
`dotnet {{tool}} help --search WORDS`, and add --json to get any help answer as JSON. The examples in this help use
the packages Example.Tools and Example.Headers from a local test feed: use your own package ids.

## Install details

Skip `dotnet new tool-manifest` when .config/dotnet-tools.json already exists, and commit that file. In GitHub
Actions, set up .NET 10 with actions/setup-dotnet, run `dotnet tool restore`, and then run `dotnet {{tool}}` (full
steps: [[#ci-steps]]).

`dotnet tool install` and `dotnet tool restore` also read the nuget.config files of the current folder. If they clear
nuget.org or map this package away from it, the install fails (fixes in [[package-sources]]).

For one machine, install it globally and run it as {{tool}}, without the `dotnet` prefix. A global {{tool}} and a
local one can be different versions:

```shell
dotnet tool install -g DemaConsulting.NuGetInstaller
```

This help describes {{tool}} {{version}}.

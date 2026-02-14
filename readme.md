Output similar to `tree /a /f`, but a bit more convenient if using Sliver.

- Allows setting a maxdepth
- Allows controlling wether or not to descend into hidden directories
- Can be run directly from Sliver as an alias

Can of course be used without Sliver, but usefulness descends rapidly.

## Usage
```
sliver (WEE_EYEBALL) > tree '' -h

[*] tree output:
Usage: SharpTree [params...] [path]
  -d, --depth <n>         Maximum depth for directory descending (current: 2, -1 is infinity)
  -a                      List all files, even hidden ones
  -x                      Descend into hidden directories
```

```
sliver (WEE_EYEBALL) > tree

[*] tree output:
C:\Users\someuser
|-- 3D Objects/ [R]
|-- Contacts/ [R]
|-- Desktop/ [R]
|   |-- Nmap - Zenmap GUI.lnk
|   |-- Process Hacker 2.lnk
|-- Documents/ [R]
|   |-- Visual Studio 2022/
|   |   |-- Code Snippets/ ..
|   |   |-- Templates/ ..
|   |   +-- Visualizers/ ..
|-- Downloads/ [R]
|-- Favorites/ [R]
|   |-- Links/ [R]
|   |-- Bing.url
|-- Links/ [R]
|   |-- Desktop.lnk
|   +-- Downloads.lnk
|-- Music/ [R]
|-- OneDrive/ [R]
|-- Pictures/ [R]
|   |-- Camera Roll/ [R]
|   |-- Saved Pictures/ [R]
|-- Saved Games/ [R]
|-- Videos/ [R]
+-- stager.exe
```

- The `..` after a directory means maxdepth has been reached, and there might be more here
- The letters in brackets, `[..]` are file attributes,
    - `R` = read only
    - `H` = hidden
    - `S` = system
    - `J` = reparse point (or junction)

Using arguments in Sliver can be a bit tricky, but basically:
```
sliver (WEE_EYEBALL) > tree '' -a -x 'c:\$recycle.bin\'

[*] tree output:
c:\$recycle.bin\
|-- S-1-5-18/ [HS]
|   [ACCESS DENIED]
|-- S-1-5-21-8412240641-280394533-3154469444-1000/ [HS]
|   [ACCESS DENIED]
+-- S-1-5-21-8412240641-280394533-3154469444-1001/ [HS]
    +-- desktop.ini [HS]
```

`tree -- -a -x c:\\$recycle.bin` would also work, but not `tree -- -a -x c:\\$recycle.bin\\`.

## Sliver
```
execute-assembly SharpTree.exe
```

Or install it as an [alias](https://sliver.sh/docs?name=Aliases+and+Extensions), `alias.json`:
```json
{
  "name": "SharpTree",
  "version": "0.0.0",
  "command_name": "tree",
  "original_author": "@jsundin",
  "repo_url": "https://github.com/jsundin/SharpTree",
  "help": "Directory tree view",

  "entrypoint": "Main",
  "allow_args": true,
  "default_args": "",
  "is_reflective": false,
  "is_assembly": true,
  "files": [
    {
      "os": "windows",
      "arch": "amd64",
      "path": "SharpTree.exe"
    },
    {
      "os": "windows",
      "arch": "386",
      "path": "SharpTree.exe"
    }
  ]
}
```

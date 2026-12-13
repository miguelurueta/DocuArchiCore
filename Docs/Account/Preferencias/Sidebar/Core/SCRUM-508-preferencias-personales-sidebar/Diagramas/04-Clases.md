# 04-Clases

```mermaid
classDiagram
class code_controller["PreferenciaSidebarController [code]"]
class code_service["PreferenciaSidebarService [code]"]
class code_iservice["IPreferenciaSidebarService [code]"]
class code_repository["PreferenciaSidebarRepository [code]"]
class code_irepository["IPreferenciaSidebarRepository [code]"]
class code_owner["PropietarioSidebarService [code]"]
class code_iowner["IPropietarioSidebarService [code]"]
code_controller --> code_iservice
code_service ..|> code_iservice
code_service --> code_irepository
code_service --> code_iowner
code_repository ..|> code_irepository
code_owner ..|> code_iowner
```

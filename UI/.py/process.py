import re
from pathlib import Path

STRICT_PREFAB_COMPS = False

COLUMNS = [
    "comp_name",
    "field_name",
    "field_type",
    "enum_base",
    "enum_flag",
    "id",
    "apl",
    "min",
    "max",
    "x",
    "prefab_comp",
    "prefab_field",
    "prefab_field_type",
    "bpl",
]
COL_COUNT = 14

INPUT_FILE = Path(__file__).parent / "comp.txt"

CURRENT_FOLDER = Path(__file__).parent

PRIMITIVE_TYPES = {
    "float",
    "double",
    "int",
    "int2",
    "bool",
    "short",
    "sbyte",
    "byte",
    "ushort",
    "uint",
    "long",
    "ulong",
}
ULONG_ENUMS = {"Resource"}


def make_dir(path: Path) -> Path:
    path.mkdir(exist_ok=True)
    return path


ENUMS_FOLDER = make_dir(CURRENT_FOLDER.parent.parent / "Enums")
BINDINGS_FOLDER = make_dir(CURRENT_FOLDER.parent.parent / "Bindings")
HELPERS_FOLDER = make_dir(CURRENT_FOLDER.parent.parent / "Helpers")
SYSTEMS_FOLDER = make_dir(CURRENT_FOLDER.parent.parent / "Systems")
UI_WRITER_FOLDER = make_dir(CURRENT_FOLDER.parent / "src" / "types")

BldgComponentInfo_FILE = BINDINGS_FOLDER / "BldgComponentInfo.cs"
UpdateValueType_FILE = ENUMS_FOLDER / "UpdateValueType.cs"
ComponentName_FILE = ENUMS_FOLDER / "ComponentName.cs"
ComponentName_Get_FILE = HELPERS_FOLDER / "ComponentName_Get.cs"
Helper_TryLimit_FILE = HELPERS_FOLDER / "UVTHelper_TryLimit.cs"
ValueFormat_Get_FILE = HELPERS_FOLDER / "ValueFormat_Get.cs"
TryApply_FILE = SYSTEMS_FOLDER / "SelectedPrefabModifierSystem_TryApply.cs"
SIP_Comp_FILE = SYSTEMS_FOLDER / "SIPSystem_Component.cs"
UI_Writer_FILE = UI_WRITER_FOLDER / "BldgComponentInfo.tsx"
UI_UVT_Type_FILE = UI_WRITER_FOLDER / "UpdateValueType.tsx"


def field_short(field_name: str) -> str:
    return field_name.replace("m_", "", 1)


def comp_lower(comp_name: str) -> str:
    if not comp_name:
        return ""
    return comp_name[0].lower() + comp_name[1:]


def prefab_var(prefab_comp: str) -> str:
    return f"p_{comp_lower(prefab_comp)}"


def utv_conv(field_type: str) -> str:
    if field_type == "RoadTypes":
        field_type = "Game.Net.RoadTypes"
    return {
        "float": "UVTHelper.ConvertToFloat(modifiedValue)",
        "int": "UVTHelper.ConvertToInt(modifiedValue)",
        "int2": "UVTHelper.ConvertToInt2(modifiedValue)",
        "bool": "UVTHelper.ConvertToBool(modifiedValue)",
        "short": "UVTHelper.ConvertToShort(modifiedValue)",
        "sbyte": "UVTHelper.ConvertToSByte(modifiedValue)",
        "byte": "UVTHelper.ConvertToByte(modifiedValue)",
    }.get(field_type, f"({field_type})modifiedValue")


def valueFormatCS(field_type: str) -> str:
    return {
        "float": "Float",
        "int": "Int",
        "int2": "Int2",
        "bool": "Bool",
        "short": "Short",
        "sbyte": "SByte",
        "byte": "Byte",
        "Resource": "Ulong",
    }.get(field_type, f"Int")


def valueFormatJS(field_type: str) -> str:
    return {
        "float": "number",
        "int": "number",
        "int2": "Number2",
        "bool": "boolean",
        "short": "number",
        "sbyte": "number",
        "byte": "number",
        "CoverageService": "number",
        "MaintenanceType": "number",
        "RoadTypes": "number",
        "EnergyTypes": "number",
        "SizeClass": "number",
        "PolicePurpose": "number",
        "TransportType": "number",
        "AllowedWaterTypes": "number",
        "WorkplaceComplexity": "number",
        "Resource": "string",
    }.get(field_type, f"Unknown")


def defsBackend(field_type: str) -> str:
    return {
        "bool": "false",
    }.get(field_type, f"0")


def to_bool(value) -> bool:
    try:
        if value is None or str(value).strip() == "":
            return False
        return int(value) == 1
    except (ValueError, TypeError):
        return False


def split_multi(value: str) -> list[str]:
    return [p.strip() for p in re.split(r"[/,;|]", value) if p.strip()]


def group_fields(components: dict, key_fn) -> dict:
    grouped: dict = {}
    for comp_info in components.values():
        for field in comp_info["fields"]:
            grouped.setdefault(key_fn(field), []).append(field)
    return grouped


def data_cast(field: dict) -> str:
    """Cast for the data (component) field, driven by enum_base."""
    if field["enum_base"] == "":
        return ""
    if field["enum_base"] != "ulong" and field["type"] != "Resource":
        return "(int)"
    return "(ulong)"


def prefab_cast(field: dict) -> str:
    """Cast for the prefab field, driven by prefab_field_type only."""
    p_type = field["prefab_type"]
    if p_type == "":
        return data_cast(field)
    if p_type in PRIMITIVE_TYPES:
        return ""
    if p_type in ULONG_ENUMS:
        return "(ulong)"
    return "(int)"


def original_block(field: dict, lower: str) -> str:
    name = field["name"]

    if field["bpl"]:
        return "originalValue = AlternateGetOriginal(prefabBase, valueType);"

    data_expr = f"UVTHelper.ConvertToLong({data_cast(field)}{lower}.{name})"

    if field["prefab_comps"]:
        p = prefab_var(field["prefab_comps"][0])
        p_field = field["prefab_fields"][0] if field["prefab_fields"] else name
        prefab_expr = f"UVTHelper.ConvertToLong({prefab_cast(field)}{p}.{p_field})"
        if STRICT_PREFAB_COMPS:
            return f"originalValue = {prefab_expr};"
        return f"originalValue = {p} != null ? {prefab_expr} : {data_expr};"

    return f"originalValue = {data_expr}; // WARNING: no prefab source"


def parse_file(path: Path) -> dict:
    components: dict = {}

    with path.open(encoding="utf-8") as f:
        for line_no, line in enumerate(f, 1):
            line = line.rstrip("\n")
            if not line.strip():
                continue

            parts = line.split("\t")
            if len(parts) < COL_COUNT:
                raise ValueError(
                    f"Line {line_no}: Expected {COL_COUNT} columns, got {len(parts)}"
                )

            row = dict(zip(COLUMNS, (p.strip() for p in parts)))

            if row["x"].lower() == "x":
                continue

            comp_name = row["comp_name"]
            if comp_name not in components:
                components[comp_name] = {
                    "name": comp_name,
                    "lower": comp_lower(comp_name),
                    "fields": [],
                    "prefab_comps": [],
                }

            short = field_short(row["field_name"])

            bpl = to_bool(row["bpl"])
            if not bpl:
                prefab_comps = split_multi(row["prefab_comp"])
            else:
                prefab_comps = []

            components[comp_name]["fields"].append(
                {
                    "name": row["field_name"],
                    "short": short,
                    "full": f"{comp_name}_{short}",
                    "type": row["field_type"],
                    "id": row["id"],
                    "apl": to_bool(row["apl"]),
                    "bpl": bpl,
                    "min": row["min"],
                    "max": row["max"],
                    "enum_base": row["enum_base"],
                    "enum_flag": row["enum_flag"],
                    "prefab_comps": prefab_comps,
                    "prefab_fields": split_multi(row["prefab_field"]),
                    "prefab_type": row["prefab_field_type"],
                }
            )

            for p in prefab_comps:
                if p not in components[comp_name]["prefab_comps"]:
                    components[comp_name]["prefab_comps"].append(p)

    return {name: comp for name, comp in components.items() if comp["fields"]}


comp_comp_lower = comp_lower


def validate(components: dict) -> None:
    seen_ids: dict = {}
    seen_names: dict = {}
    problems = []
    for comp in components.values():
        for field in comp["fields"]:
            if field["id"] in seen_ids:
                problems.append(
                    f"duplicate id {field['id']}: {seen_ids[field['id']]} / {field['full']}"
                )
            seen_ids[field["id"]] = field["full"]
            if field["full"] in seen_names:
                problems.append(f"duplicate name {field['full']}")
            seen_names[field["full"]] = True
            if not field["id"].isdigit():
                problems.append(f"non-numeric id for {field['full']}: '{field['id']}'")
    if problems:
        raise ValueError("comp.txt problems:\n  " + "\n  ".join(problems))


def write_file(path: Path, text: str) -> None:
    path.write_text(text, encoding="utf-8")
    print(f"{path} created")


if __name__ == "__main__":
    data = parse_file(INPUT_FILE)
    validate(data)
    grouped_by_format = group_fields(data, lambda f: valueFormatCS(f["type"]))
    grouped_by_type = group_fields(data, lambda f: f["type"])

    text1 = """namespace AdvancedBuildingControl.Enums
{
    public enum UpdateValueType : ushort
    {
        //start
        _None = 0,
        _All = 1,
"""
    text2 = """namespace AdvancedBuildingControl.Enums
{
    public enum ComponentName
    {
        _None,

        //start
"""
    text3 = """using AdvancedBuildingControl.Enums;

namespace AdvancedBuildingControl.Helpers
{
    public partial class UVTHelper
    {
        public static ComponentName GetComponentName(UpdateValueType updateValueType)
        {
            switch (updateValueType)
            {
                case UpdateValueType._None:
                case UpdateValueType._All:
                    break;

                // start
"""
    text4 = """using System;
using AdvancedBuildingControl.Enums;

namespace AdvancedBuildingControl.Helpers
{
    public partial class UVTHelper
    {
"""

    def text5_f(v1: str):
        return f"""using AdvancedBuildingControl.Enums;

namespace AdvancedBuildingControl.Helpers
{{
    public partial class UVTHelper
    {{
        public static ValueFormat GetValueFormat(UpdateValueType updateValueType)
        {{
            switch (updateValueType)
            {{
                case UpdateValueType._None:
                case UpdateValueType._All:
                    break;

                // start
{v1}                //end
            }}

            return ValueFormat.Unknown;
        }}
    }}
}}
"""

    text5 = ""

    text6 = """using Colossal.UI.Binding;
using Game.Net;
using Game.Prefabs;
using Game.Simulation;
using Game.Vehicles;
using StarQ.Shared.Extensions;
using Unity.Mathematics;

namespace AdvancedBuildingControl.Bindings
{
    public class BldgComponentInfo : IJsonWritable
    {
"""
    text6_1 = """
        public void Write(IJsonWriter writer)
        {
            writer.TypeBegin(GetType().FullName);

            //start
"""
    text7_1 = """using AdvancedBuildingControl.Enums;
using AdvancedBuildingControl.Helpers;
using Colossal.Entities;
using Game;
using Game.Prefabs;
using Game.Simulation;
using Game.Vehicles;
using StarQ.Shared.Extensions;
using Unity.Entities;

namespace AdvancedBuildingControl.Systems
{
    public partial class SelectedPrefabModifierSystem : GameSystemBase
    {
        public bool TryApply(
            Entity selectedPrefab,
            PrefabBase prefabBase,
            UpdateValueType valueType,
            long modifiedValue,
            out long originalValue
        )
        {
            originalValue = -1L;
            LogHelper.SendLog($"TryApply: {valueType}, {modifiedValue}", LogLevel.DEVD);
            if (prefabBase == null)
                return false;
            ComponentName componentName = UVTHelper.GetComponentName(valueType);
"""
    text7_2 = ""
    text7_3 = """            //end

            switch (componentName)
            {
                case ComponentName._None:
                    return false;

                //start
"""
    text7_4 = ""
    text7_5 = """                //end
                default:
                    break;
            }

            switch (valueType)
            {
                case UpdateValueType._None:
                    return true;
                case UpdateValueType._All:
                    return true;
                //start
"""
    text7_6 = ""
    text8 = """
using AdvancedBuildingControl.Bindings;
using Colossal.Entities;
using Game.Prefabs;
using StarQ.Shared.Extensions.UI;

namespace AdvancedBuildingControl.Systems
{
    public partial class SIPSystem : ExtendedInfoSectionBase
    {
        public void CheckComponents()
        {
            BldgComponentInfo c = new();
            //start
"""

    def text9_f(v1: str, v2: str):
        return f"""
import {{ Number2 }} from "cs2/bindings";
import {{ UpdateValueType }} from "types/UpdateValueType";
import {{ ValueFormat }} from "types/ValueFormat";

export interface BldgComponentInfo {{
    {v1}
}}

export const getValueType = (v: UpdateValueType) => {{
    switch (v) {{
        {v2}
    }}
}}

"""

    text9_1 = ""

    text10 = """
export enum UpdateValueType {
  _None = 0,
  _All = 1,
"""
    declared_prefab_vars: set = set()
    bpl_fields: list = []
    fallback_fields: list = []
    text7_x = ""
    for comp, info in data.items():
        lower = info["lower"]
        text2 += f"        {comp},\n"
        text3_1 = ""
        text6 += f"        public bool {comp} {{ get; set; }} = false;\n"
        text7_2 += f"            {comp} {lower} = default;\n"
        for p in info["prefab_comps"]:
            if p not in declared_prefab_vars:
                declared_prefab_vars.add(p)
                text7_x += f"            {p} {prefab_var(p)} = default;\n"

        conds = [f"!EntityManager.TryGetComponent(selectedPrefab, out {lower})"]
        prefab_gets = ""

        for p in info["prefab_comps"]:
            if STRICT_PREFAB_COMPS:
                conds.append(f"!prefabBase.TryGet(out {prefab_var(p)})")
            else:
                prefab_gets += (
                    f"prefabBase.TryGet(out {prefab_var(p)});\n                    "
                )

        text7_4 += (
            f"                case ComponentName.{comp}:\n"
            f"                    if ({' || '.join(conds)})\n"
            f"                        return false;\n"
            f"                    {prefab_gets}break;\n"
        )

        xpl = ""
        text6_1 += f"            writer.PropertyName(nameof({comp}));\n            writer.Write({comp});\n"
        text9_1 += f"  {comp}: boolean;\n"

        # print(comp)
        for field in info["fields"]:
            id_ = field["id"]
            full = field["full"]
            f_type = field["type"]
            name = field["name"]

            text1 += f"        {full} = {id_},\n"
            text3_1 += f"                case UpdateValueType.{full}:\n"
            text6 += f"        public {f_type} {full} {{ get; set; }} = {defsBackend(f_type)};\n"

            apl = (
                "AdditionalPostApply(selectedPrefab, modifiedValue, valueType);"
                if field["apl"]
                else ""
            )

            writer_write = f"{full}"

            if field["enum_base"] != "":
                if field["enum_base"] != "ulong" and f_type != "Resource":
                    writer_write = f"(int){writer_write}"
                else:
                    writer_write = f"((ulong){writer_write}).ToString()"

            if field["bpl"]:
                bpl_fields.append(full)
            elif not field["prefab_comps"]:
                fallback_fields.append(full)

            text7_6 += f"""
                case UpdateValueType.{full}:
                    {original_block(field, lower)}
                    {lower}.{name} = {utv_conv(f_type)};
                    EntityManager.SetOrAdd(selectedPrefab, {lower});{apl}
                    return true;
"""
            xpl += f"c.{full} = {lower}.{name};"
            if f_type == "float":
                writer_write = f"MathHelper.Float2Double({writer_write})"
            text6_1 += f"            writer.PropertyName(nameof({full}));\n            writer.Write({writer_write});\n"

            text9_1 += f"  {full}: {valueFormatJS(f_type)};"
            text10 += f"{full} = {id_},"

        text3 += f"{text3_1}                    return ComponentName.{comp};\n"
        text8 += f"""if (EntityManager.TryGetComponent(selectedPrefab, out {comp} {lower}))
{{
    c.{comp} = true;
    {xpl}
}}"""
    text7_2 += text7_x

    for fmt, items in grouped_by_format.items():
        for field in items:
            text5 += f"                case UpdateValueType.{field['full']}:\n"
        text5 += f"                    return ValueFormat.{fmt};\n"

    for f_type, items in grouped_by_type.items():
        body = ""
        for field in items:
            if not (field["min"] or field["max"]):
                continue
            body += f"                case UpdateValueType.{field['full']}:\n                    clamp = true;\n"
            if field["min"]:
                body += f"                    min = {field['min']};\n"
            if field["max"]:
                body += f"                    max = {field['max']};\n"
            body += "                    break;\n"
        if body:
            text4 += f"""        public static void TryLimit(UpdateValueType updateValueType, ref {f_type} value)
        {{
            bool clamp;
            {f_type} min = {f_type}.MinValue;
            {f_type} max = {f_type}.MaxValue;
            switch (updateValueType)
            {{
{body}
                default:
                    return;
            }}
            if (clamp)
                value = Math.Clamp(value, min, max);
        }}

"""

    text1 += """        //end
    }
}
"""
    text2 += """        //end
    }
}
"""
    text3 += """                //end
            }

            return ComponentName._None;
        }
    }
}
"""
    text4 += """    }
}
"""
    text6 += """
        //end
"""
    text6_1 += """            //end
            writer.TypeEnd();
        }
    }
}
"""
    text7_7 = """
                //end
                default:
                    return false;
            }
        }
    }
}
"""
    text7 = text7_1 + text7_2 + text7_3 + text7_4 + text7_5 + text7_6 + text7_7
    text8 += """
            //end
            bldgComponentInfo = c;
        }
    }
}"""
    text10 += "}"

    write_file(UpdateValueType_FILE, text1)
    write_file(ComponentName_FILE, text2)
    write_file(ComponentName_Get_FILE, text3)
    write_file(Helper_TryLimit_FILE, text4)
    write_file(ValueFormat_Get_FILE, text5_f(text5))
    write_file(BldgComponentInfo_FILE, text6 + text6_1)
    write_file(TryApply_FILE, text7)
    write_file(SIP_Comp_FILE, text8)
    write_file(UI_Writer_FILE, text9_f(text9_1, text5))
    write_file(UI_UVT_Type_FILE, text10)

    if bpl_fields:
        print("\nImplement these in AlternateGetOriginal (bpl):")
        for name in bpl_fields:
            print(f"  UpdateValueType.{name}")
    if fallback_fields:
        print(
            "\nNo prefab source, original read from the entity (may already be modified):"
        )
        for name in fallback_fields:
            print(f"  {name}")

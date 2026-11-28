import { ModRegistrar } from "cs2/modding";
import { BuildingEditorPanel } from "mods/BuildingEditorPanel";
import { SIPSystem } from "mods/SIPSection";

const register: ModRegistrar = moduleRegistry => {
  moduleRegistry.extend(
    "game-ui/game/components/selected-info-panel/selected-info-sections/selected-info-sections.tsx",
    "selectedInfoSectionComponents",
    SIPSystem,
  );

  // moduleRegistry.append("UniversalModMenu", ABCPanelButton, 71);
  moduleRegistry.append("Game", BuildingEditorPanel);
};

export default register;

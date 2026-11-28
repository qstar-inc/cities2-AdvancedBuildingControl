using AdvancedBuildingControl.Enums;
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
            AttractionData attractionData = default;
            BatteryData batteryData = default;
            BuildingPropertyData buildingPropertyData = default;
            BuildingTerraformData buildingTerraformData = default;
            CargoTransportStationData cargoTransportStationData = default;
            ConsumptionData consumptionData = default;
            CoverageData coverageData = default;
            DeathcareFacilityData deathcareFacilityData = default;
            DestructibleObjectData destructibleObjectData = default;
            EmergencyGeneratorData emergencyGeneratorData = default;
            EmergencyShelterData emergencyShelterData = default;
            FireStationData fireStationData = default;
            GarbageFacilityData garbageFacilityData = default;
            GarbagePoweredData garbagePoweredData = default;
            GroundWaterPoweredData groundWaterPoweredData = default;
            HospitalData hospitalData = default;
            MailBoxData mailBoxData = default;
            MaintenanceDepotData maintenanceDepotData = default;
            ParkData parkData = default;
            ParkingFacilityData parkingFacilityData = default;
            PoliceStationData policeStationData = default;
            PostFacilityData postFacilityData = default;
            PowerPlantData powerPlantData = default;
            PrisonData prisonData = default;
            SchoolData schoolData = default;
            SewageOutletData sewageOutletData = default;
            SolarPoweredData solarPoweredData = default;
            SpawnableBuildingData spawnableBuildingData = default;
            StorageCompanyData storageCompanyData = default;
            TelecomFacilityData telecomFacilityData = default;
            TransportDepotData transportDepotData = default;
            TransportStationData transportStationData = default;
            WaterPoweredData waterPoweredData = default;
            WaterPumpingStationData waterPumpingStationData = default;
            WindPoweredData windPoweredData = default;
            WorkplaceData workplaceData = default;
            Attraction p_attraction = default;
            Battery p_battery = default;
            BuildingProperties p_buildingProperties = default;
            BuildingTerraformOverride p_buildingTerraformOverride = default;
            CargoTransportStation p_cargoTransportStation = default;
            ServiceCoverage p_serviceCoverage = default;
            DeathcareFacility p_deathcareFacility = default;
            DestructibleObject p_destructibleObject = default;
            EmergencyGenerator p_emergencyGenerator = default;
            EmergencyShelter p_emergencyShelter = default;
            FireStation p_fireStation = default;
            GarbageFacility p_garbageFacility = default;
            GarbagePowered p_garbagePowered = default;
            GroundWaterPowered p_groundWaterPowered = default;
            Hospital p_hospital = default;
            PostFacility p_postFacility = default;
            MaintenanceDepot p_maintenanceDepot = default;
            Park p_park = default;
            ParkingFacility p_parkingFacility = default;
            PoliceStation p_policeStation = default;
            PowerPlant p_powerPlant = default;
            Prison p_prison = default;
            School p_school = default;
            SewageOutlet p_sewageOutlet = default;
            SolarPowered p_solarPowered = default;
            TelecomFacility p_telecomFacility = default;
            TransportDepot p_transportDepot = default;
            TransportStation p_transportStation = default;
            WaterPowered p_waterPowered = default;
            WaterPumpingStation p_waterPumpingStation = default;
            WindPowered p_windPowered = default;
            Workplace p_workplace = default;
            //end

            switch (componentName)
            {
                case ComponentName._None:
                    return false;

                //start
                case ComponentName.AttractionData:
                    if (!EntityManager.TryGetComponent(selectedPrefab, out attractionData))
                        return false;
                    prefabBase.TryGet(out p_attraction);
                    break;
                case ComponentName.BatteryData:
                    if (!EntityManager.TryGetComponent(selectedPrefab, out batteryData))
                        return false;
                    prefabBase.TryGet(out p_battery);
                    break;
                case ComponentName.BuildingPropertyData:
                    if (!EntityManager.TryGetComponent(selectedPrefab, out buildingPropertyData))
                        return false;
                    prefabBase.TryGet(out p_buildingProperties);
                    break;
                case ComponentName.BuildingTerraformData:
                    if (!EntityManager.TryGetComponent(selectedPrefab, out buildingTerraformData))
                        return false;
                    prefabBase.TryGet(out p_buildingTerraformOverride);
                    break;
                case ComponentName.CargoTransportStationData:
                    if (
                        !EntityManager.TryGetComponent(
                            selectedPrefab,
                            out cargoTransportStationData
                        )
                    )
                        return false;
                    prefabBase.TryGet(out p_cargoTransportStation);
                    break;
                case ComponentName.ConsumptionData:
                    if (!EntityManager.TryGetComponent(selectedPrefab, out consumptionData))
                        return false;
                    break;
                case ComponentName.CoverageData:
                    if (!EntityManager.TryGetComponent(selectedPrefab, out coverageData))
                        return false;
                    prefabBase.TryGet(out p_serviceCoverage);
                    break;
                case ComponentName.DeathcareFacilityData:
                    if (!EntityManager.TryGetComponent(selectedPrefab, out deathcareFacilityData))
                        return false;
                    prefabBase.TryGet(out p_deathcareFacility);
                    break;
                case ComponentName.DestructibleObjectData:
                    if (!EntityManager.TryGetComponent(selectedPrefab, out destructibleObjectData))
                        return false;
                    prefabBase.TryGet(out p_destructibleObject);
                    break;
                case ComponentName.EmergencyGeneratorData:
                    if (!EntityManager.TryGetComponent(selectedPrefab, out emergencyGeneratorData))
                        return false;
                    prefabBase.TryGet(out p_emergencyGenerator);
                    break;
                case ComponentName.EmergencyShelterData:
                    if (!EntityManager.TryGetComponent(selectedPrefab, out emergencyShelterData))
                        return false;
                    prefabBase.TryGet(out p_emergencyShelter);
                    break;
                case ComponentName.FireStationData:
                    if (!EntityManager.TryGetComponent(selectedPrefab, out fireStationData))
                        return false;
                    prefabBase.TryGet(out p_fireStation);
                    break;
                case ComponentName.GarbageFacilityData:
                    if (!EntityManager.TryGetComponent(selectedPrefab, out garbageFacilityData))
                        return false;
                    prefabBase.TryGet(out p_garbageFacility);
                    break;
                case ComponentName.GarbagePoweredData:
                    if (!EntityManager.TryGetComponent(selectedPrefab, out garbagePoweredData))
                        return false;
                    prefabBase.TryGet(out p_garbagePowered);
                    break;
                case ComponentName.GroundWaterPoweredData:
                    if (!EntityManager.TryGetComponent(selectedPrefab, out groundWaterPoweredData))
                        return false;
                    prefabBase.TryGet(out p_groundWaterPowered);
                    break;
                case ComponentName.HospitalData:
                    if (!EntityManager.TryGetComponent(selectedPrefab, out hospitalData))
                        return false;
                    prefabBase.TryGet(out p_hospital);
                    break;
                case ComponentName.MailBoxData:
                    if (!EntityManager.TryGetComponent(selectedPrefab, out mailBoxData))
                        return false;
                    prefabBase.TryGet(out p_postFacility);
                    break;
                case ComponentName.MaintenanceDepotData:
                    if (!EntityManager.TryGetComponent(selectedPrefab, out maintenanceDepotData))
                        return false;
                    prefabBase.TryGet(out p_maintenanceDepot);
                    break;
                case ComponentName.ParkData:
                    if (!EntityManager.TryGetComponent(selectedPrefab, out parkData))
                        return false;
                    prefabBase.TryGet(out p_park);
                    break;
                case ComponentName.ParkingFacilityData:
                    if (!EntityManager.TryGetComponent(selectedPrefab, out parkingFacilityData))
                        return false;
                    prefabBase.TryGet(out p_parkingFacility);
                    break;
                case ComponentName.PoliceStationData:
                    if (!EntityManager.TryGetComponent(selectedPrefab, out policeStationData))
                        return false;
                    prefabBase.TryGet(out p_policeStation);
                    break;
                case ComponentName.PostFacilityData:
                    if (!EntityManager.TryGetComponent(selectedPrefab, out postFacilityData))
                        return false;
                    prefabBase.TryGet(out p_postFacility);
                    break;
                case ComponentName.PowerPlantData:
                    if (!EntityManager.TryGetComponent(selectedPrefab, out powerPlantData))
                        return false;
                    prefabBase.TryGet(out p_powerPlant);
                    break;
                case ComponentName.PrisonData:
                    if (!EntityManager.TryGetComponent(selectedPrefab, out prisonData))
                        return false;
                    prefabBase.TryGet(out p_prison);
                    break;
                case ComponentName.SchoolData:
                    if (!EntityManager.TryGetComponent(selectedPrefab, out schoolData))
                        return false;
                    prefabBase.TryGet(out p_school);
                    break;
                case ComponentName.SewageOutletData:
                    if (!EntityManager.TryGetComponent(selectedPrefab, out sewageOutletData))
                        return false;
                    prefabBase.TryGet(out p_sewageOutlet);
                    break;
                case ComponentName.SolarPoweredData:
                    if (!EntityManager.TryGetComponent(selectedPrefab, out solarPoweredData))
                        return false;
                    prefabBase.TryGet(out p_solarPowered);
                    break;
                case ComponentName.SpawnableBuildingData:
                    if (!EntityManager.TryGetComponent(selectedPrefab, out spawnableBuildingData))
                        return false;
                    break;
                case ComponentName.StorageCompanyData:
                    if (!EntityManager.TryGetComponent(selectedPrefab, out storageCompanyData))
                        return false;
                    prefabBase.TryGet(out p_cargoTransportStation);
                    break;
                case ComponentName.TelecomFacilityData:
                    if (!EntityManager.TryGetComponent(selectedPrefab, out telecomFacilityData))
                        return false;
                    prefabBase.TryGet(out p_telecomFacility);
                    break;
                case ComponentName.TransportDepotData:
                    if (!EntityManager.TryGetComponent(selectedPrefab, out transportDepotData))
                        return false;
                    prefabBase.TryGet(out p_transportDepot);
                    break;
                case ComponentName.TransportStationData:
                    if (!EntityManager.TryGetComponent(selectedPrefab, out transportStationData))
                        return false;
                    prefabBase.TryGet(out p_transportStation);
                    prefabBase.TryGet(out p_cargoTransportStation);
                    break;
                case ComponentName.WaterPoweredData:
                    if (!EntityManager.TryGetComponent(selectedPrefab, out waterPoweredData))
                        return false;
                    prefabBase.TryGet(out p_waterPowered);
                    break;
                case ComponentName.WaterPumpingStationData:
                    if (!EntityManager.TryGetComponent(selectedPrefab, out waterPumpingStationData))
                        return false;
                    prefabBase.TryGet(out p_waterPumpingStation);
                    break;
                case ComponentName.WindPoweredData:
                    if (!EntityManager.TryGetComponent(selectedPrefab, out windPoweredData))
                        return false;
                    prefabBase.TryGet(out p_windPowered);
                    break;
                case ComponentName.WorkplaceData:
                    if (!EntityManager.TryGetComponent(selectedPrefab, out workplaceData))
                        return false;
                    prefabBase.TryGet(out p_workplace);
                    break;
                //end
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

                case UpdateValueType.AttractionData_Attractiveness:
                    originalValue =
                        p_attraction != null
                            ? UVTHelper.ConvertToLong(p_attraction.m_Attractiveness)
                            : UVTHelper.ConvertToLong(attractionData.m_Attractiveness);
                    attractionData.m_Attractiveness = UVTHelper.ConvertToInt(modifiedValue);
                    EntityManager.SetOrAdd(selectedPrefab, attractionData);
                    return true;

                case UpdateValueType.BatteryData_Capacity:
                    originalValue =
                        p_battery != null
                            ? UVTHelper.ConvertToLong(p_battery.m_Capacity)
                            : UVTHelper.ConvertToLong(batteryData.m_Capacity);
                    batteryData.m_Capacity = UVTHelper.ConvertToInt(modifiedValue);
                    EntityManager.SetOrAdd(selectedPrefab, batteryData);
                    return true;

                case UpdateValueType.BatteryData_PowerOutput:
                    originalValue =
                        p_battery != null
                            ? UVTHelper.ConvertToLong(p_battery.m_PowerOutput)
                            : UVTHelper.ConvertToLong(batteryData.m_PowerOutput);
                    batteryData.m_PowerOutput = UVTHelper.ConvertToInt(modifiedValue);
                    EntityManager.SetOrAdd(selectedPrefab, batteryData);
                    return true;

                case UpdateValueType.BuildingPropertyData_ResidentialProperties:
                    originalValue =
                        p_buildingProperties != null
                            ? UVTHelper.ConvertToLong(p_buildingProperties.m_ResidentialProperties)
                            : UVTHelper.ConvertToLong(buildingPropertyData.m_ResidentialProperties);
                    buildingPropertyData.m_ResidentialProperties = UVTHelper.ConvertToInt(
                        modifiedValue
                    );
                    EntityManager.SetOrAdd(selectedPrefab, buildingPropertyData);
                    return true;

                case UpdateValueType.BuildingPropertyData_SpaceMultiplier:
                    originalValue =
                        p_buildingProperties != null
                            ? UVTHelper.ConvertToLong(p_buildingProperties.m_SpaceMultiplier)
                            : UVTHelper.ConvertToLong(buildingPropertyData.m_SpaceMultiplier);
                    buildingPropertyData.m_SpaceMultiplier = UVTHelper.ConvertToFloat(
                        modifiedValue
                    );
                    EntityManager.SetOrAdd(selectedPrefab, buildingPropertyData);
                    return true;

                case UpdateValueType.BuildingTerraformData_DontRaise:
                    originalValue =
                        p_buildingTerraformOverride != null
                            ? UVTHelper.ConvertToLong(p_buildingTerraformOverride.m_DontRaise)
                            : UVTHelper.ConvertToLong(buildingTerraformData.m_DontRaise);
                    buildingTerraformData.m_DontRaise = UVTHelper.ConvertToBool(modifiedValue);
                    EntityManager.SetOrAdd(selectedPrefab, buildingTerraformData);
                    return true;

                case UpdateValueType.BuildingTerraformData_DontLower:
                    originalValue =
                        p_buildingTerraformOverride != null
                            ? UVTHelper.ConvertToLong(p_buildingTerraformOverride.m_DontLower)
                            : UVTHelper.ConvertToLong(buildingTerraformData.m_DontLower);
                    buildingTerraformData.m_DontLower = UVTHelper.ConvertToBool(modifiedValue);
                    EntityManager.SetOrAdd(selectedPrefab, buildingTerraformData);
                    return true;

                case UpdateValueType.CargoTransportStationData_WorkMultiplier:
                    originalValue =
                        p_cargoTransportStation != null
                            ? UVTHelper.ConvertToLong(p_cargoTransportStation.m_WorkMultiplier)
                            : UVTHelper.ConvertToLong(cargoTransportStationData.m_WorkMultiplier);
                    cargoTransportStationData.m_WorkMultiplier = UVTHelper.ConvertToFloat(
                        modifiedValue
                    );
                    EntityManager.SetOrAdd(selectedPrefab, cargoTransportStationData);
                    return true;

                case UpdateValueType.ConsumptionData_Upkeep:
                    originalValue = AlternateGetOriginal(prefabBase, valueType);
                    consumptionData.m_Upkeep = UVTHelper.ConvertToInt(modifiedValue);
                    EntityManager.SetOrAdd(selectedPrefab, consumptionData);
                    AdditionalPostApply(selectedPrefab, modifiedValue, valueType);
                    return true;

                case UpdateValueType.ConsumptionData_ElectricityConsumption:
                    originalValue = AlternateGetOriginal(prefabBase, valueType);
                    consumptionData.m_ElectricityConsumption = UVTHelper.ConvertToFloat(
                        modifiedValue
                    );
                    EntityManager.SetOrAdd(selectedPrefab, consumptionData);
                    return true;

                case UpdateValueType.ConsumptionData_WaterConsumption:
                    originalValue = AlternateGetOriginal(prefabBase, valueType);
                    consumptionData.m_WaterConsumption = UVTHelper.ConvertToFloat(modifiedValue);
                    EntityManager.SetOrAdd(selectedPrefab, consumptionData);
                    return true;

                case UpdateValueType.ConsumptionData_GarbageAccumulation:
                    originalValue = AlternateGetOriginal(prefabBase, valueType);
                    consumptionData.m_GarbageAccumulation = UVTHelper.ConvertToFloat(modifiedValue);
                    EntityManager.SetOrAdd(selectedPrefab, consumptionData);
                    return true;

                case UpdateValueType.ConsumptionData_TelecomNeed:
                    originalValue = AlternateGetOriginal(prefabBase, valueType);
                    consumptionData.m_TelecomNeed = UVTHelper.ConvertToFloat(modifiedValue);
                    EntityManager.SetOrAdd(selectedPrefab, consumptionData);
                    return true;

                case UpdateValueType.CoverageData_Range:
                    originalValue =
                        p_serviceCoverage != null
                            ? UVTHelper.ConvertToLong(p_serviceCoverage.m_Range)
                            : UVTHelper.ConvertToLong(coverageData.m_Range);
                    coverageData.m_Range = UVTHelper.ConvertToFloat(modifiedValue);
                    EntityManager.SetOrAdd(selectedPrefab, coverageData);
                    return true;

                case UpdateValueType.CoverageData_Capacity:
                    originalValue =
                        p_serviceCoverage != null
                            ? UVTHelper.ConvertToLong(p_serviceCoverage.m_Capacity)
                            : UVTHelper.ConvertToLong(coverageData.m_Capacity);
                    coverageData.m_Capacity = UVTHelper.ConvertToFloat(modifiedValue);
                    EntityManager.SetOrAdd(selectedPrefab, coverageData);
                    return true;

                case UpdateValueType.CoverageData_Magnitude:
                    originalValue =
                        p_serviceCoverage != null
                            ? UVTHelper.ConvertToLong(p_serviceCoverage.m_Magnitude)
                            : UVTHelper.ConvertToLong(coverageData.m_Magnitude);
                    coverageData.m_Magnitude = UVTHelper.ConvertToFloat(modifiedValue);
                    EntityManager.SetOrAdd(selectedPrefab, coverageData);
                    return true;

                case UpdateValueType.DeathcareFacilityData_HearseCapacity:
                    originalValue =
                        p_deathcareFacility != null
                            ? UVTHelper.ConvertToLong(p_deathcareFacility.m_HearseCapacity)
                            : UVTHelper.ConvertToLong(deathcareFacilityData.m_HearseCapacity);
                    deathcareFacilityData.m_HearseCapacity = UVTHelper.ConvertToInt(modifiedValue);
                    EntityManager.SetOrAdd(selectedPrefab, deathcareFacilityData);
                    return true;

                case UpdateValueType.DeathcareFacilityData_StorageCapacity:
                    originalValue =
                        p_deathcareFacility != null
                            ? UVTHelper.ConvertToLong(p_deathcareFacility.m_StorageCapacity)
                            : UVTHelper.ConvertToLong(deathcareFacilityData.m_StorageCapacity);
                    deathcareFacilityData.m_StorageCapacity = UVTHelper.ConvertToInt(modifiedValue);
                    EntityManager.SetOrAdd(selectedPrefab, deathcareFacilityData);
                    return true;

                case UpdateValueType.DeathcareFacilityData_ProcessingRate:
                    originalValue =
                        p_deathcareFacility != null
                            ? UVTHelper.ConvertToLong(p_deathcareFacility.m_ProcessingRate)
                            : UVTHelper.ConvertToLong(deathcareFacilityData.m_ProcessingRate);
                    deathcareFacilityData.m_ProcessingRate = UVTHelper.ConvertToFloat(
                        modifiedValue
                    );
                    EntityManager.SetOrAdd(selectedPrefab, deathcareFacilityData);
                    return true;

                case UpdateValueType.DeathcareFacilityData_LongTermStorage:
                    originalValue =
                        p_deathcareFacility != null
                            ? UVTHelper.ConvertToLong(p_deathcareFacility.m_LongTermStorage)
                            : UVTHelper.ConvertToLong(deathcareFacilityData.m_LongTermStorage);
                    deathcareFacilityData.m_LongTermStorage = UVTHelper.ConvertToBool(
                        modifiedValue
                    );
                    EntityManager.SetOrAdd(selectedPrefab, deathcareFacilityData);
                    return true;

                case UpdateValueType.DestructibleObjectData_FireHazard:
                    originalValue =
                        p_destructibleObject != null
                            ? UVTHelper.ConvertToLong(p_destructibleObject.m_FireHazard)
                            : UVTHelper.ConvertToLong(destructibleObjectData.m_FireHazard);
                    destructibleObjectData.m_FireHazard = UVTHelper.ConvertToFloat(modifiedValue);
                    EntityManager.SetOrAdd(selectedPrefab, destructibleObjectData);
                    return true;

                case UpdateValueType.DestructibleObjectData_StructuralIntegrity:
                    originalValue =
                        p_destructibleObject != null
                            ? UVTHelper.ConvertToLong(p_destructibleObject.m_StructuralIntegrity)
                            : UVTHelper.ConvertToLong(destructibleObjectData.m_StructuralIntegrity);
                    destructibleObjectData.m_StructuralIntegrity = UVTHelper.ConvertToFloat(
                        modifiedValue
                    );
                    EntityManager.SetOrAdd(selectedPrefab, destructibleObjectData);
                    return true;

                case UpdateValueType.EmergencyGeneratorData_ElectricityProduction:
                    originalValue =
                        p_emergencyGenerator != null
                            ? UVTHelper.ConvertToLong(p_emergencyGenerator.m_ElectricityProduction)
                            : UVTHelper.ConvertToLong(
                                emergencyGeneratorData.m_ElectricityProduction
                            );
                    emergencyGeneratorData.m_ElectricityProduction = UVTHelper.ConvertToInt(
                        modifiedValue
                    );
                    EntityManager.SetOrAdd(selectedPrefab, emergencyGeneratorData);
                    return true;

                case UpdateValueType.EmergencyShelterData_ShelterCapacity:
                    originalValue =
                        p_emergencyShelter != null
                            ? UVTHelper.ConvertToLong(p_emergencyShelter.m_ShelterCapacity)
                            : UVTHelper.ConvertToLong(emergencyShelterData.m_ShelterCapacity);
                    emergencyShelterData.m_ShelterCapacity = UVTHelper.ConvertToInt(modifiedValue);
                    EntityManager.SetOrAdd(selectedPrefab, emergencyShelterData);
                    return true;

                case UpdateValueType.EmergencyShelterData_VehicleCapacity:
                    originalValue =
                        p_emergencyShelter != null
                            ? UVTHelper.ConvertToLong(p_emergencyShelter.m_VehicleCapacity)
                            : UVTHelper.ConvertToLong(emergencyShelterData.m_VehicleCapacity);
                    emergencyShelterData.m_VehicleCapacity = UVTHelper.ConvertToInt(modifiedValue);
                    EntityManager.SetOrAdd(selectedPrefab, emergencyShelterData);
                    return true;

                case UpdateValueType.FireStationData_FireEngineCapacity:
                    originalValue =
                        p_fireStation != null
                            ? UVTHelper.ConvertToLong(p_fireStation.m_FireEngineCapacity)
                            : UVTHelper.ConvertToLong(fireStationData.m_FireEngineCapacity);
                    fireStationData.m_FireEngineCapacity = UVTHelper.ConvertToInt(modifiedValue);
                    EntityManager.SetOrAdd(selectedPrefab, fireStationData);
                    return true;

                case UpdateValueType.FireStationData_FireHelicopterCapacity:
                    originalValue =
                        p_fireStation != null
                            ? UVTHelper.ConvertToLong(p_fireStation.m_FireHelicopterCapacity)
                            : UVTHelper.ConvertToLong(fireStationData.m_FireHelicopterCapacity);
                    fireStationData.m_FireHelicopterCapacity = UVTHelper.ConvertToInt(
                        modifiedValue
                    );
                    EntityManager.SetOrAdd(selectedPrefab, fireStationData);
                    return true;

                case UpdateValueType.FireStationData_DisasterResponseCapacity:
                    originalValue =
                        p_fireStation != null
                            ? UVTHelper.ConvertToLong(p_fireStation.m_DisasterResponseCapacity)
                            : UVTHelper.ConvertToLong(fireStationData.m_DisasterResponseCapacity);
                    fireStationData.m_DisasterResponseCapacity = UVTHelper.ConvertToInt(
                        modifiedValue
                    );
                    EntityManager.SetOrAdd(selectedPrefab, fireStationData);
                    return true;

                case UpdateValueType.FireStationData_VehicleEfficiency:
                    originalValue =
                        p_fireStation != null
                            ? UVTHelper.ConvertToLong(p_fireStation.m_VehicleEfficiency)
                            : UVTHelper.ConvertToLong(fireStationData.m_VehicleEfficiency);
                    fireStationData.m_VehicleEfficiency = UVTHelper.ConvertToFloat(modifiedValue);
                    EntityManager.SetOrAdd(selectedPrefab, fireStationData);
                    return true;

                case UpdateValueType.GarbageFacilityData_GarbageCapacity:
                    originalValue =
                        p_garbageFacility != null
                            ? UVTHelper.ConvertToLong(p_garbageFacility.m_GarbageCapacity)
                            : UVTHelper.ConvertToLong(garbageFacilityData.m_GarbageCapacity);
                    garbageFacilityData.m_GarbageCapacity = UVTHelper.ConvertToInt(modifiedValue);
                    EntityManager.SetOrAdd(selectedPrefab, garbageFacilityData);
                    return true;

                case UpdateValueType.GarbageFacilityData_VehicleCapacity:
                    originalValue =
                        p_garbageFacility != null
                            ? UVTHelper.ConvertToLong(p_garbageFacility.m_VehicleCapacity)
                            : UVTHelper.ConvertToLong(garbageFacilityData.m_VehicleCapacity);
                    garbageFacilityData.m_VehicleCapacity = UVTHelper.ConvertToInt(modifiedValue);
                    EntityManager.SetOrAdd(selectedPrefab, garbageFacilityData);
                    return true;

                case UpdateValueType.GarbageFacilityData_TransportCapacity:
                    originalValue =
                        p_garbageFacility != null
                            ? UVTHelper.ConvertToLong(p_garbageFacility.m_TransportCapacity)
                            : UVTHelper.ConvertToLong(garbageFacilityData.m_TransportCapacity);
                    garbageFacilityData.m_TransportCapacity = UVTHelper.ConvertToInt(modifiedValue);
                    EntityManager.SetOrAdd(selectedPrefab, garbageFacilityData);
                    return true;

                case UpdateValueType.GarbageFacilityData_ProcessingSpeed:
                    originalValue =
                        p_garbageFacility != null
                            ? UVTHelper.ConvertToLong(p_garbageFacility.m_ProcessingSpeed)
                            : UVTHelper.ConvertToLong(garbageFacilityData.m_ProcessingSpeed);
                    garbageFacilityData.m_ProcessingSpeed = UVTHelper.ConvertToInt(modifiedValue);
                    EntityManager.SetOrAdd(selectedPrefab, garbageFacilityData);
                    return true;

                case UpdateValueType.GarbageFacilityData_IndustrialWasteOnly:
                    originalValue =
                        p_garbageFacility != null
                            ? UVTHelper.ConvertToLong(p_garbageFacility.m_IndustrialWasteOnly)
                            : UVTHelper.ConvertToLong(garbageFacilityData.m_IndustrialWasteOnly);
                    garbageFacilityData.m_IndustrialWasteOnly = UVTHelper.ConvertToBool(
                        modifiedValue
                    );
                    EntityManager.SetOrAdd(selectedPrefab, garbageFacilityData);
                    return true;

                case UpdateValueType.GarbageFacilityData_LongTermStorage:
                    originalValue =
                        p_garbageFacility != null
                            ? UVTHelper.ConvertToLong(p_garbageFacility.m_LongTermStorage)
                            : UVTHelper.ConvertToLong(garbageFacilityData.m_LongTermStorage);
                    garbageFacilityData.m_LongTermStorage = UVTHelper.ConvertToBool(modifiedValue);
                    EntityManager.SetOrAdd(selectedPrefab, garbageFacilityData);
                    return true;

                case UpdateValueType.GarbagePoweredData_Capacity:
                    originalValue =
                        p_garbagePowered != null
                            ? UVTHelper.ConvertToLong(p_garbagePowered.m_Capacity)
                            : UVTHelper.ConvertToLong(garbagePoweredData.m_Capacity);
                    garbagePoweredData.m_Capacity = UVTHelper.ConvertToInt(modifiedValue);
                    EntityManager.SetOrAdd(selectedPrefab, garbagePoweredData);
                    return true;

                case UpdateValueType.GarbagePoweredData_ProductionPerUnit:
                    originalValue =
                        p_garbagePowered != null
                            ? UVTHelper.ConvertToLong(p_garbagePowered.m_ProductionPerUnit)
                            : UVTHelper.ConvertToLong(garbagePoweredData.m_ProductionPerUnit);
                    garbagePoweredData.m_ProductionPerUnit = UVTHelper.ConvertToFloat(
                        modifiedValue
                    );
                    EntityManager.SetOrAdd(selectedPrefab, garbagePoweredData);
                    return true;

                case UpdateValueType.GroundWaterPoweredData_Production:
                    originalValue =
                        p_groundWaterPowered != null
                            ? UVTHelper.ConvertToLong(p_groundWaterPowered.m_Production)
                            : UVTHelper.ConvertToLong(groundWaterPoweredData.m_Production);
                    groundWaterPoweredData.m_Production = UVTHelper.ConvertToInt(modifiedValue);
                    EntityManager.SetOrAdd(selectedPrefab, groundWaterPoweredData);
                    return true;

                case UpdateValueType.GroundWaterPoweredData_MaximumGroundWater:
                    originalValue =
                        p_groundWaterPowered != null
                            ? UVTHelper.ConvertToLong(p_groundWaterPowered.m_MaximumGroundWater)
                            : UVTHelper.ConvertToLong(groundWaterPoweredData.m_MaximumGroundWater);
                    groundWaterPoweredData.m_MaximumGroundWater = UVTHelper.ConvertToInt(
                        modifiedValue
                    );
                    EntityManager.SetOrAdd(selectedPrefab, groundWaterPoweredData);
                    return true;

                case UpdateValueType.HospitalData_AmbulanceCapacity:
                    originalValue =
                        p_hospital != null
                            ? UVTHelper.ConvertToLong(p_hospital.m_AmbulanceCapacity)
                            : UVTHelper.ConvertToLong(hospitalData.m_AmbulanceCapacity);
                    hospitalData.m_AmbulanceCapacity = UVTHelper.ConvertToInt(modifiedValue);
                    EntityManager.SetOrAdd(selectedPrefab, hospitalData);
                    return true;

                case UpdateValueType.HospitalData_MedicalHelicopterCapacity:
                    originalValue =
                        p_hospital != null
                            ? UVTHelper.ConvertToLong(p_hospital.m_MedicalHelicopterCapacity)
                            : UVTHelper.ConvertToLong(hospitalData.m_MedicalHelicopterCapacity);
                    hospitalData.m_MedicalHelicopterCapacity = UVTHelper.ConvertToInt(
                        modifiedValue
                    );
                    EntityManager.SetOrAdd(selectedPrefab, hospitalData);
                    return true;

                case UpdateValueType.HospitalData_PatientCapacity:
                    originalValue =
                        p_hospital != null
                            ? UVTHelper.ConvertToLong(p_hospital.m_PatientCapacity)
                            : UVTHelper.ConvertToLong(hospitalData.m_PatientCapacity);
                    hospitalData.m_PatientCapacity = UVTHelper.ConvertToInt(modifiedValue);
                    EntityManager.SetOrAdd(selectedPrefab, hospitalData);
                    return true;

                case UpdateValueType.HospitalData_TreatmentBonus:
                    originalValue =
                        p_hospital != null
                            ? UVTHelper.ConvertToLong(p_hospital.m_TreatmentBonus)
                            : UVTHelper.ConvertToLong(hospitalData.m_TreatmentBonus);
                    hospitalData.m_TreatmentBonus = UVTHelper.ConvertToInt(modifiedValue);
                    EntityManager.SetOrAdd(selectedPrefab, hospitalData);
                    return true;

                case UpdateValueType.HospitalData_HealthRange:
                    originalValue =
                        p_hospital != null
                            ? UVTHelper.ConvertToLong(p_hospital.m_HealthRange)
                            : UVTHelper.ConvertToLong(hospitalData.m_HealthRange);
                    hospitalData.m_HealthRange = UVTHelper.ConvertToInt2(modifiedValue);
                    EntityManager.SetOrAdd(selectedPrefab, hospitalData);
                    return true;

                case UpdateValueType.HospitalData_TreatDiseases:
                    originalValue =
                        p_hospital != null
                            ? UVTHelper.ConvertToLong(p_hospital.m_TreatDiseases)
                            : UVTHelper.ConvertToLong(hospitalData.m_TreatDiseases);
                    hospitalData.m_TreatDiseases = UVTHelper.ConvertToBool(modifiedValue);
                    EntityManager.SetOrAdd(selectedPrefab, hospitalData);
                    return true;

                case UpdateValueType.HospitalData_TreatInjuries:
                    originalValue =
                        p_hospital != null
                            ? UVTHelper.ConvertToLong(p_hospital.m_TreatInjuries)
                            : UVTHelper.ConvertToLong(hospitalData.m_TreatInjuries);
                    hospitalData.m_TreatInjuries = UVTHelper.ConvertToBool(modifiedValue);
                    EntityManager.SetOrAdd(selectedPrefab, hospitalData);
                    return true;

                case UpdateValueType.MailBoxData_MailCapacity:
                    originalValue =
                        p_postFacility != null
                            ? UVTHelper.ConvertToLong(p_postFacility.m_MailBoxCapacity)
                            : UVTHelper.ConvertToLong(mailBoxData.m_MailCapacity);
                    mailBoxData.m_MailCapacity = UVTHelper.ConvertToInt(modifiedValue);
                    EntityManager.SetOrAdd(selectedPrefab, mailBoxData);
                    return true;

                case UpdateValueType.MaintenanceDepotData_MaintenanceType:
                    originalValue =
                        p_maintenanceDepot != null
                            ? UVTHelper.ConvertToLong((int)p_maintenanceDepot.m_MaintenanceType)
                            : UVTHelper.ConvertToLong((int)maintenanceDepotData.m_MaintenanceType);
                    maintenanceDepotData.m_MaintenanceType = (MaintenanceType)modifiedValue;
                    EntityManager.SetOrAdd(selectedPrefab, maintenanceDepotData);
                    return true;

                case UpdateValueType.MaintenanceDepotData_VehicleCapacity:
                    originalValue =
                        p_maintenanceDepot != null
                            ? UVTHelper.ConvertToLong(p_maintenanceDepot.m_VehicleCapacity)
                            : UVTHelper.ConvertToLong(maintenanceDepotData.m_VehicleCapacity);
                    maintenanceDepotData.m_VehicleCapacity = UVTHelper.ConvertToInt(modifiedValue);
                    EntityManager.SetOrAdd(selectedPrefab, maintenanceDepotData);
                    return true;

                case UpdateValueType.MaintenanceDepotData_VehicleEfficiency:
                    originalValue =
                        p_maintenanceDepot != null
                            ? UVTHelper.ConvertToLong(p_maintenanceDepot.m_VehicleEfficiency)
                            : UVTHelper.ConvertToLong(maintenanceDepotData.m_VehicleEfficiency);
                    maintenanceDepotData.m_VehicleEfficiency = UVTHelper.ConvertToFloat(
                        modifiedValue
                    );
                    EntityManager.SetOrAdd(selectedPrefab, maintenanceDepotData);
                    return true;

                case UpdateValueType.ParkData_MaintenancePool:
                    originalValue =
                        p_park != null
                            ? UVTHelper.ConvertToLong(p_park.m_MaintenancePool)
                            : UVTHelper.ConvertToLong(parkData.m_MaintenancePool);
                    parkData.m_MaintenancePool = UVTHelper.ConvertToShort(modifiedValue);
                    EntityManager.SetOrAdd(selectedPrefab, parkData);
                    return true;

                case UpdateValueType.ParkData_AllowHomeless:
                    originalValue =
                        p_park != null
                            ? UVTHelper.ConvertToLong(p_park.m_AllowHomeless)
                            : UVTHelper.ConvertToLong(parkData.m_AllowHomeless);
                    parkData.m_AllowHomeless = UVTHelper.ConvertToBool(modifiedValue);
                    EntityManager.SetOrAdd(selectedPrefab, parkData);
                    AdditionalPostApply(selectedPrefab, modifiedValue, valueType);
                    return true;

                case UpdateValueType.ParkingFacilityData_RoadTypes:
                    originalValue =
                        p_parkingFacility != null
                            ? UVTHelper.ConvertToLong((int)p_parkingFacility.m_RoadTypes)
                            : UVTHelper.ConvertToLong((int)parkingFacilityData.m_RoadTypes);
                    parkingFacilityData.m_RoadTypes = (Game.Net.RoadTypes)modifiedValue;
                    EntityManager.SetOrAdd(selectedPrefab, parkingFacilityData);
                    return true;

                case UpdateValueType.ParkingFacilityData_ComfortFactor:
                    originalValue =
                        p_parkingFacility != null
                            ? UVTHelper.ConvertToLong(p_parkingFacility.m_ComfortFactor)
                            : UVTHelper.ConvertToLong(parkingFacilityData.m_ComfortFactor);
                    parkingFacilityData.m_ComfortFactor = UVTHelper.ConvertToFloat(modifiedValue);
                    EntityManager.SetOrAdd(selectedPrefab, parkingFacilityData);
                    return true;

                case UpdateValueType.ParkingFacilityData_GarageMarkerCapacity:
                    originalValue =
                        p_parkingFacility != null
                            ? UVTHelper.ConvertToLong(p_parkingFacility.m_GarageMarkerCapacity)
                            : UVTHelper.ConvertToLong(parkingFacilityData.m_GarageMarkerCapacity);
                    parkingFacilityData.m_GarageMarkerCapacity = UVTHelper.ConvertToInt(
                        modifiedValue
                    );
                    EntityManager.SetOrAdd(selectedPrefab, parkingFacilityData);
                    return true;

                case UpdateValueType.PoliceStationData_PatrolCarCapacity:
                    originalValue =
                        p_policeStation != null
                            ? UVTHelper.ConvertToLong(p_policeStation.m_PatrolCarCapacity)
                            : UVTHelper.ConvertToLong(policeStationData.m_PatrolCarCapacity);
                    policeStationData.m_PatrolCarCapacity = UVTHelper.ConvertToInt(modifiedValue);
                    EntityManager.SetOrAdd(selectedPrefab, policeStationData);
                    return true;

                case UpdateValueType.PoliceStationData_PoliceHelicopterCapacity:
                    originalValue =
                        p_policeStation != null
                            ? UVTHelper.ConvertToLong(p_policeStation.m_PoliceHelicopterCapacity)
                            : UVTHelper.ConvertToLong(policeStationData.m_PoliceHelicopterCapacity);
                    policeStationData.m_PoliceHelicopterCapacity = UVTHelper.ConvertToInt(
                        modifiedValue
                    );
                    EntityManager.SetOrAdd(selectedPrefab, policeStationData);
                    return true;

                case UpdateValueType.PoliceStationData_JailCapacity:
                    originalValue =
                        p_policeStation != null
                            ? UVTHelper.ConvertToLong(p_policeStation.m_JailCapacity)
                            : UVTHelper.ConvertToLong(policeStationData.m_JailCapacity);
                    policeStationData.m_JailCapacity = UVTHelper.ConvertToInt(modifiedValue);
                    EntityManager.SetOrAdd(selectedPrefab, policeStationData);
                    return true;

                case UpdateValueType.PoliceStationData_PurposeMask:
                    originalValue =
                        p_policeStation != null
                            ? UVTHelper.ConvertToLong((int)p_policeStation.m_Purposes)
                            : UVTHelper.ConvertToLong((int)policeStationData.m_PurposeMask);
                    policeStationData.m_PurposeMask = (PolicePurpose)modifiedValue;
                    EntityManager.SetOrAdd(selectedPrefab, policeStationData);
                    return true;

                case UpdateValueType.PostFacilityData_PostVanCapacity:
                    originalValue =
                        p_postFacility != null
                            ? UVTHelper.ConvertToLong(p_postFacility.m_PostVanCapacity)
                            : UVTHelper.ConvertToLong(postFacilityData.m_PostVanCapacity);
                    postFacilityData.m_PostVanCapacity = UVTHelper.ConvertToInt(modifiedValue);
                    EntityManager.SetOrAdd(selectedPrefab, postFacilityData);
                    return true;

                case UpdateValueType.PostFacilityData_PostTruckCapacity:
                    originalValue =
                        p_postFacility != null
                            ? UVTHelper.ConvertToLong(p_postFacility.m_PostTruckCapacity)
                            : UVTHelper.ConvertToLong(postFacilityData.m_PostTruckCapacity);
                    postFacilityData.m_PostTruckCapacity = UVTHelper.ConvertToInt(modifiedValue);
                    EntityManager.SetOrAdd(selectedPrefab, postFacilityData);
                    return true;

                case UpdateValueType.PostFacilityData_MailCapacity:
                    originalValue =
                        p_postFacility != null
                            ? UVTHelper.ConvertToLong(p_postFacility.m_MailStorageCapacity)
                            : UVTHelper.ConvertToLong(postFacilityData.m_MailCapacity);
                    postFacilityData.m_MailCapacity = UVTHelper.ConvertToInt(modifiedValue);
                    EntityManager.SetOrAdd(selectedPrefab, postFacilityData);
                    return true;

                case UpdateValueType.PostFacilityData_SortingRate:
                    originalValue =
                        p_postFacility != null
                            ? UVTHelper.ConvertToLong(p_postFacility.m_SortingRate)
                            : UVTHelper.ConvertToLong(postFacilityData.m_SortingRate);
                    postFacilityData.m_SortingRate = UVTHelper.ConvertToInt(modifiedValue);
                    EntityManager.SetOrAdd(selectedPrefab, postFacilityData);
                    return true;

                case UpdateValueType.PowerPlantData_ElectricityProduction:
                    originalValue =
                        p_powerPlant != null
                            ? UVTHelper.ConvertToLong(p_powerPlant.m_ElectricityProduction)
                            : UVTHelper.ConvertToLong(powerPlantData.m_ElectricityProduction);
                    powerPlantData.m_ElectricityProduction = UVTHelper.ConvertToInt(modifiedValue);
                    EntityManager.SetOrAdd(selectedPrefab, powerPlantData);
                    return true;

                case UpdateValueType.PrisonData_PrisonVanCapacity:
                    originalValue =
                        p_prison != null
                            ? UVTHelper.ConvertToLong(p_prison.m_PrisonVanCapacity)
                            : UVTHelper.ConvertToLong(prisonData.m_PrisonVanCapacity);
                    prisonData.m_PrisonVanCapacity = UVTHelper.ConvertToInt(modifiedValue);
                    EntityManager.SetOrAdd(selectedPrefab, prisonData);
                    return true;

                case UpdateValueType.PrisonData_PrisonerCapacity:
                    originalValue =
                        p_prison != null
                            ? UVTHelper.ConvertToLong(p_prison.m_PrisonerCapacity)
                            : UVTHelper.ConvertToLong(prisonData.m_PrisonerCapacity);
                    prisonData.m_PrisonerCapacity = UVTHelper.ConvertToInt(modifiedValue);
                    EntityManager.SetOrAdd(selectedPrefab, prisonData);
                    return true;

                case UpdateValueType.PrisonData_PrisonerWellbeing:
                    originalValue =
                        p_prison != null
                            ? UVTHelper.ConvertToLong(p_prison.m_PrisonerWellbeing)
                            : UVTHelper.ConvertToLong(prisonData.m_PrisonerWellbeing);
                    prisonData.m_PrisonerWellbeing = UVTHelper.ConvertToSByte(modifiedValue);
                    EntityManager.SetOrAdd(selectedPrefab, prisonData);
                    return true;

                case UpdateValueType.PrisonData_PrisonerHealth:
                    originalValue =
                        p_prison != null
                            ? UVTHelper.ConvertToLong(p_prison.m_PrisonerHealth)
                            : UVTHelper.ConvertToLong(prisonData.m_PrisonerHealth);
                    prisonData.m_PrisonerHealth = UVTHelper.ConvertToSByte(modifiedValue);
                    EntityManager.SetOrAdd(selectedPrefab, prisonData);
                    return true;

                case UpdateValueType.SchoolData_StudentCapacity:
                    originalValue =
                        p_school != null
                            ? UVTHelper.ConvertToLong(p_school.m_StudentCapacity)
                            : UVTHelper.ConvertToLong(schoolData.m_StudentCapacity);
                    schoolData.m_StudentCapacity = UVTHelper.ConvertToInt(modifiedValue);
                    EntityManager.SetOrAdd(selectedPrefab, schoolData);
                    return true;

                case UpdateValueType.SchoolData_GraduationModifier:
                    originalValue =
                        p_school != null
                            ? UVTHelper.ConvertToLong(p_school.m_GraduationModifier)
                            : UVTHelper.ConvertToLong(schoolData.m_GraduationModifier);
                    schoolData.m_GraduationModifier = UVTHelper.ConvertToFloat(modifiedValue);
                    EntityManager.SetOrAdd(selectedPrefab, schoolData);
                    return true;

                case UpdateValueType.SchoolData_EducationLevel:
                    originalValue =
                        p_school != null
                            ? UVTHelper.ConvertToLong((int)p_school.m_Level)
                            : UVTHelper.ConvertToLong(schoolData.m_EducationLevel);
                    schoolData.m_EducationLevel = UVTHelper.ConvertToByte(modifiedValue);
                    EntityManager.SetOrAdd(selectedPrefab, schoolData);
                    return true;

                case UpdateValueType.SchoolData_StudentWellbeing:
                    originalValue =
                        p_school != null
                            ? UVTHelper.ConvertToLong(p_school.m_StudentWellbeing)
                            : UVTHelper.ConvertToLong(schoolData.m_StudentWellbeing);
                    schoolData.m_StudentWellbeing = UVTHelper.ConvertToSByte(modifiedValue);
                    EntityManager.SetOrAdd(selectedPrefab, schoolData);
                    return true;

                case UpdateValueType.SchoolData_StudentHealth:
                    originalValue =
                        p_school != null
                            ? UVTHelper.ConvertToLong(p_school.m_StudentHealth)
                            : UVTHelper.ConvertToLong(schoolData.m_StudentHealth);
                    schoolData.m_StudentHealth = UVTHelper.ConvertToSByte(modifiedValue);
                    EntityManager.SetOrAdd(selectedPrefab, schoolData);
                    return true;

                case UpdateValueType.SewageOutletData_Capacity:
                    originalValue =
                        p_sewageOutlet != null
                            ? UVTHelper.ConvertToLong(p_sewageOutlet.m_Capacity)
                            : UVTHelper.ConvertToLong(sewageOutletData.m_Capacity);
                    sewageOutletData.m_Capacity = UVTHelper.ConvertToInt(modifiedValue);
                    EntityManager.SetOrAdd(selectedPrefab, sewageOutletData);
                    return true;

                case UpdateValueType.SewageOutletData_Purification:
                    originalValue =
                        p_sewageOutlet != null
                            ? UVTHelper.ConvertToLong(p_sewageOutlet.m_Purification)
                            : UVTHelper.ConvertToLong(sewageOutletData.m_Purification);
                    sewageOutletData.m_Purification = UVTHelper.ConvertToFloat(modifiedValue);
                    EntityManager.SetOrAdd(selectedPrefab, sewageOutletData);
                    return true;

                case UpdateValueType.SolarPoweredData_Production:
                    originalValue =
                        p_solarPowered != null
                            ? UVTHelper.ConvertToLong(p_solarPowered.m_Production)
                            : UVTHelper.ConvertToLong(solarPoweredData.m_Production);
                    solarPoweredData.m_Production = UVTHelper.ConvertToInt(modifiedValue);
                    EntityManager.SetOrAdd(selectedPrefab, solarPoweredData);
                    return true;

                case UpdateValueType.SpawnableBuildingData_Level:
                    originalValue = AlternateGetOriginal(prefabBase, valueType);
                    spawnableBuildingData.m_Level = UVTHelper.ConvertToByte(modifiedValue);
                    EntityManager.SetOrAdd(selectedPrefab, spawnableBuildingData);
                    return true;

                case UpdateValueType.StorageCompanyData_TransportInterval:
                    originalValue =
                        p_cargoTransportStation != null
                            ? UVTHelper.ConvertToLong(p_cargoTransportStation.m_TransportInterval)
                            : UVTHelper.ConvertToLong(storageCompanyData.m_TransportInterval);
                    storageCompanyData.m_TransportInterval = UVTHelper.ConvertToInt2(modifiedValue);
                    EntityManager.SetOrAdd(selectedPrefab, storageCompanyData);
                    return true;

                case UpdateValueType.TelecomFacilityData_Range:
                    originalValue =
                        p_telecomFacility != null
                            ? UVTHelper.ConvertToLong(p_telecomFacility.m_Range)
                            : UVTHelper.ConvertToLong(telecomFacilityData.m_Range);
                    telecomFacilityData.m_Range = UVTHelper.ConvertToFloat(modifiedValue);
                    EntityManager.SetOrAdd(selectedPrefab, telecomFacilityData);
                    return true;

                case UpdateValueType.TelecomFacilityData_NetworkCapacity:
                    originalValue =
                        p_telecomFacility != null
                            ? UVTHelper.ConvertToLong(p_telecomFacility.m_NetworkCapacity)
                            : UVTHelper.ConvertToLong(telecomFacilityData.m_NetworkCapacity);
                    telecomFacilityData.m_NetworkCapacity = UVTHelper.ConvertToFloat(modifiedValue);
                    EntityManager.SetOrAdd(selectedPrefab, telecomFacilityData);
                    return true;

                case UpdateValueType.TelecomFacilityData_PenetrateTerrain:
                    originalValue =
                        p_telecomFacility != null
                            ? UVTHelper.ConvertToLong(p_telecomFacility.m_PenetrateTerrain)
                            : UVTHelper.ConvertToLong(telecomFacilityData.m_PenetrateTerrain);
                    telecomFacilityData.m_PenetrateTerrain = UVTHelper.ConvertToBool(modifiedValue);
                    EntityManager.SetOrAdd(selectedPrefab, telecomFacilityData);
                    return true;

                case UpdateValueType.TransportDepotData_TransportType:
                    originalValue =
                        p_transportDepot != null
                            ? UVTHelper.ConvertToLong((int)p_transportDepot.m_TransportType)
                            : UVTHelper.ConvertToLong((int)transportDepotData.m_TransportType);
                    transportDepotData.m_TransportType = (TransportType)modifiedValue;
                    EntityManager.SetOrAdd(selectedPrefab, transportDepotData);
                    return true;

                case UpdateValueType.TransportDepotData_EnergyTypes:
                    originalValue =
                        p_transportDepot != null
                            ? UVTHelper.ConvertToLong((int)p_transportDepot.m_EnergyTypes)
                            : UVTHelper.ConvertToLong((int)transportDepotData.m_EnergyTypes);
                    transportDepotData.m_EnergyTypes = (EnergyTypes)modifiedValue;
                    EntityManager.SetOrAdd(selectedPrefab, transportDepotData);
                    return true;

                case UpdateValueType.TransportDepotData_SizeClass:
                    originalValue = AlternateGetOriginal(prefabBase, valueType);
                    transportDepotData.m_SizeClass = (SizeClass)modifiedValue;
                    EntityManager.SetOrAdd(selectedPrefab, transportDepotData);
                    return true;

                case UpdateValueType.TransportDepotData_DispatchCenter:
                    originalValue =
                        p_transportDepot != null
                            ? UVTHelper.ConvertToLong(p_transportDepot.m_DispatchCenter)
                            : UVTHelper.ConvertToLong(transportDepotData.m_DispatchCenter);
                    transportDepotData.m_DispatchCenter = UVTHelper.ConvertToBool(modifiedValue);
                    EntityManager.SetOrAdd(selectedPrefab, transportDepotData);
                    return true;

                case UpdateValueType.TransportDepotData_VehicleCapacity:
                    originalValue =
                        p_transportDepot != null
                            ? UVTHelper.ConvertToLong(p_transportDepot.m_VehicleCapacity)
                            : UVTHelper.ConvertToLong(transportDepotData.m_VehicleCapacity);
                    transportDepotData.m_VehicleCapacity = UVTHelper.ConvertToInt(modifiedValue);
                    EntityManager.SetOrAdd(selectedPrefab, transportDepotData);
                    return true;

                case UpdateValueType.TransportDepotData_ProductionDuration:
                    originalValue =
                        p_transportDepot != null
                            ? UVTHelper.ConvertToLong(p_transportDepot.m_ProductionDuration)
                            : UVTHelper.ConvertToLong(transportDepotData.m_ProductionDuration);
                    transportDepotData.m_ProductionDuration = UVTHelper.ConvertToFloat(
                        modifiedValue
                    );
                    EntityManager.SetOrAdd(selectedPrefab, transportDepotData);
                    return true;

                case UpdateValueType.TransportDepotData_MaintenanceDuration:
                    originalValue =
                        p_transportDepot != null
                            ? UVTHelper.ConvertToLong(p_transportDepot.m_MaintenanceDuration)
                            : UVTHelper.ConvertToLong(transportDepotData.m_MaintenanceDuration);
                    transportDepotData.m_MaintenanceDuration = UVTHelper.ConvertToFloat(
                        modifiedValue
                    );
                    EntityManager.SetOrAdd(selectedPrefab, transportDepotData);
                    return true;

                case UpdateValueType.TransportStationData_ComfortFactor:
                    originalValue =
                        p_transportStation != null
                            ? UVTHelper.ConvertToLong(p_transportStation.m_ComfortFactor)
                            : UVTHelper.ConvertToLong(transportStationData.m_ComfortFactor);
                    transportStationData.m_ComfortFactor = UVTHelper.ConvertToFloat(modifiedValue);
                    EntityManager.SetOrAdd(selectedPrefab, transportStationData);
                    return true;

                case UpdateValueType.TransportStationData_LoadingFactor:
                    originalValue =
                        p_cargoTransportStation != null
                            ? UVTHelper.ConvertToLong(p_cargoTransportStation.m_LoadingFactor)
                            : UVTHelper.ConvertToLong(transportStationData.m_LoadingFactor);
                    transportStationData.m_LoadingFactor = UVTHelper.ConvertToFloat(modifiedValue);
                    EntityManager.SetOrAdd(selectedPrefab, transportStationData);
                    return true;

                case UpdateValueType.TransportStationData_CarRefuelTypes:
                    originalValue = AlternateGetOriginal(prefabBase, valueType);
                    transportStationData.m_CarRefuelTypes = (EnergyTypes)modifiedValue;
                    EntityManager.SetOrAdd(selectedPrefab, transportStationData);
                    return true;

                case UpdateValueType.TransportStationData_TrainRefuelTypes:
                    originalValue = AlternateGetOriginal(prefabBase, valueType);
                    transportStationData.m_TrainRefuelTypes = (EnergyTypes)modifiedValue;
                    EntityManager.SetOrAdd(selectedPrefab, transportStationData);
                    return true;

                case UpdateValueType.TransportStationData_WatercraftRefuelTypes:
                    originalValue = AlternateGetOriginal(prefabBase, valueType);
                    transportStationData.m_WatercraftRefuelTypes = (EnergyTypes)modifiedValue;
                    EntityManager.SetOrAdd(selectedPrefab, transportStationData);
                    return true;

                case UpdateValueType.TransportStationData_AircraftRefuelTypes:
                    originalValue = AlternateGetOriginal(prefabBase, valueType);
                    transportStationData.m_AircraftRefuelTypes = (EnergyTypes)modifiedValue;
                    EntityManager.SetOrAdd(selectedPrefab, transportStationData);
                    return true;

                case UpdateValueType.WaterPoweredData_ProductionFactor:
                    originalValue =
                        p_waterPowered != null
                            ? UVTHelper.ConvertToLong(p_waterPowered.m_ProductionFactor)
                            : UVTHelper.ConvertToLong(waterPoweredData.m_ProductionFactor);
                    waterPoweredData.m_ProductionFactor = UVTHelper.ConvertToFloat(modifiedValue);
                    EntityManager.SetOrAdd(selectedPrefab, waterPoweredData);
                    return true;

                case UpdateValueType.WaterPoweredData_CapacityFactor:
                    originalValue =
                        p_waterPowered != null
                            ? UVTHelper.ConvertToLong(p_waterPowered.m_CapacityFactor)
                            : UVTHelper.ConvertToLong(waterPoweredData.m_CapacityFactor);
                    waterPoweredData.m_CapacityFactor = UVTHelper.ConvertToFloat(modifiedValue);
                    EntityManager.SetOrAdd(selectedPrefab, waterPoweredData);
                    return true;

                case UpdateValueType.WaterPumpingStationData_Types:
                    originalValue =
                        p_waterPumpingStation != null
                            ? UVTHelper.ConvertToLong(
                                (int)p_waterPumpingStation.m_AllowedWaterTypes
                            )
                            : UVTHelper.ConvertToLong((int)waterPumpingStationData.m_Types);
                    waterPumpingStationData.m_Types = (AllowedWaterTypes)modifiedValue;
                    EntityManager.SetOrAdd(selectedPrefab, waterPumpingStationData);
                    return true;

                case UpdateValueType.WaterPumpingStationData_Capacity:
                    originalValue =
                        p_waterPumpingStation != null
                            ? UVTHelper.ConvertToLong(p_waterPumpingStation.m_Capacity)
                            : UVTHelper.ConvertToLong(waterPumpingStationData.m_Capacity);
                    waterPumpingStationData.m_Capacity = UVTHelper.ConvertToInt(modifiedValue);
                    EntityManager.SetOrAdd(selectedPrefab, waterPumpingStationData);
                    return true;

                case UpdateValueType.WaterPumpingStationData_Purification:
                    originalValue =
                        p_waterPumpingStation != null
                            ? UVTHelper.ConvertToLong(p_waterPumpingStation.m_Purification)
                            : UVTHelper.ConvertToLong(waterPumpingStationData.m_Purification);
                    waterPumpingStationData.m_Purification = UVTHelper.ConvertToFloat(
                        modifiedValue
                    );
                    EntityManager.SetOrAdd(selectedPrefab, waterPumpingStationData);
                    return true;

                case UpdateValueType.WindPoweredData_MaximumWind:
                    originalValue =
                        p_windPowered != null
                            ? UVTHelper.ConvertToLong(p_windPowered.m_MaximumWind)
                            : UVTHelper.ConvertToLong(windPoweredData.m_MaximumWind);
                    windPoweredData.m_MaximumWind = UVTHelper.ConvertToFloat(modifiedValue);
                    EntityManager.SetOrAdd(selectedPrefab, windPoweredData);
                    return true;

                case UpdateValueType.WindPoweredData_Production:
                    originalValue =
                        p_windPowered != null
                            ? UVTHelper.ConvertToLong(p_windPowered.m_Production)
                            : UVTHelper.ConvertToLong(windPoweredData.m_Production);
                    windPoweredData.m_Production = UVTHelper.ConvertToInt(modifiedValue);
                    EntityManager.SetOrAdd(selectedPrefab, windPoweredData);
                    return true;

                case UpdateValueType.WorkplaceData_Complexity:
                    originalValue =
                        p_workplace != null
                            ? UVTHelper.ConvertToLong((int)p_workplace.m_Complexity)
                            : UVTHelper.ConvertToLong((int)workplaceData.m_Complexity);
                    workplaceData.m_Complexity = (WorkplaceComplexity)modifiedValue;
                    EntityManager.SetOrAdd(selectedPrefab, workplaceData);
                    return true;

                case UpdateValueType.WorkplaceData_MaxWorkers:
                    originalValue =
                        p_workplace != null
                            ? UVTHelper.ConvertToLong(p_workplace.m_Workplaces)
                            : UVTHelper.ConvertToLong(workplaceData.m_MaxWorkers);
                    workplaceData.m_MaxWorkers = UVTHelper.ConvertToInt(modifiedValue);
                    EntityManager.SetOrAdd(selectedPrefab, workplaceData);
                    AdditionalPostApply(selectedPrefab, modifiedValue, valueType);
                    return true;

                case UpdateValueType.WorkplaceData_EveningShiftProbability:
                    originalValue =
                        p_workplace != null
                            ? UVTHelper.ConvertToLong(p_workplace.m_EveningShiftProbability)
                            : UVTHelper.ConvertToLong(workplaceData.m_EveningShiftProbability);
                    workplaceData.m_EveningShiftProbability = UVTHelper.ConvertToFloat(
                        modifiedValue
                    );
                    EntityManager.SetOrAdd(selectedPrefab, workplaceData);
                    return true;

                case UpdateValueType.WorkplaceData_NightShiftProbability:
                    originalValue =
                        p_workplace != null
                            ? UVTHelper.ConvertToLong(p_workplace.m_NightShiftProbability)
                            : UVTHelper.ConvertToLong(workplaceData.m_NightShiftProbability);
                    workplaceData.m_NightShiftProbability = UVTHelper.ConvertToFloat(modifiedValue);
                    EntityManager.SetOrAdd(selectedPrefab, workplaceData);
                    return true;

                case UpdateValueType.WorkplaceData_MinimumWorkersLimit:
                    originalValue =
                        p_workplace != null
                            ? UVTHelper.ConvertToLong(p_workplace.m_MinimumWorkersLimit)
                            : UVTHelper.ConvertToLong(workplaceData.m_MinimumWorkersLimit);
                    workplaceData.m_MinimumWorkersLimit = UVTHelper.ConvertToInt(modifiedValue);
                    EntityManager.SetOrAdd(selectedPrefab, workplaceData);
                    return true;

                case UpdateValueType.WorkplaceData_WorkConditions:
                    originalValue =
                        p_workplace != null
                            ? UVTHelper.ConvertToLong(p_workplace.m_WorkConditions)
                            : UVTHelper.ConvertToLong(workplaceData.m_WorkConditions);
                    workplaceData.m_WorkConditions = UVTHelper.ConvertToInt(modifiedValue);
                    EntityManager.SetOrAdd(selectedPrefab, workplaceData);
                    return true;

                //end
                default:
                    return false;
            }
        }
    }
}

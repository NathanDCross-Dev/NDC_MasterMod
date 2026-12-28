<configs>
	<append xpath="/blocks">
		<block name="electricChainLinkFenceOff">
			<property name="Extends" value="chainlinkFenceBottomRail"/>
			<property name="CreativeMode" value="Player"/>
			<property name="CustomIcon" value="chainlinkFenceBottomRail"/>
			<property name="CanPickup" value="false"/>
			<property name="MaxDamage" value="3000"/>
			<property class="UpgradeBlock">
				<property name="ToBlock" value="electricChainLinkFence"/>
				<property name="Item" value="electricToggleWireTool"/>
				<property name="ItemCount" value="0"/>
				<property name="UpgradeHitCount" value="1"/>
			</property>
			<property name="FilterTags" value="MC_playerBlocks,SC_playerHelpers,SC_traps"/>
		</block>

		<block name="electricChainLinkFence">
			<property name="Extends" value="chainlinkFenceBottomRail"/>
			<property name="Buff" value="buffElectricFenceDoorTouch"/>
			<property name="BuffsWhenWalkedOn" value="buffElectricFenceDoorTouch"/>
			<property name="ActiveRadiusEffects" value="buffElectricFenceDoorTouch,1.25"/>
			<property name="CustomIconTint" value="00E5FF"/>
			<property name="TintColor" value="00E5FF"/>
			<property name="ParticleName" value="electric_fence_sparks"/>
			<property name="ParticleOffset" value="0.5,1,0.5"/>
			<property name="CreativeMode" value="Player"/>
			<property name="CustomIcon" value="chainlinkFenceBottomRail"/>
			<property name="CanPickup" value="false"/>
			<property name="MaxDamage" value="3000"/>
			<property class="UpgradeBlock">
				<property name="ToBlock" value="electricChainLinkFenceOff"/>
				<property name="Item" value="electricToggleWireTool"/>
				<property name="ItemCount" value="0"/>
				<property name="UpgradeHitCount" value="1"/>
			</property>
			<property name="FilterTags" value="MC_playerBlocks,SC_playerHelpers,SC_traps"/>
		</block>

		<block name="electricIronDoorOff">
			<property name="Extends" value="ironDoorWhite"/>
			<property name="CreativeMode" value="Player"/>
			<property name="CustomIcon" value="ironDoorWhite"/>
			<property name="CanPickup" value="false"/>
			<property name="MaxDamage" value="5000"/>
			<property class="UpgradeBlock">
				<property name="ToBlock" value="electricIronDoor"/>
				<property name="Item" value="electricToggleWireTool"/>
				<property name="ItemCount" value="0"/>
				<property name="UpgradeHitCount" value="1"/>
			</property>
			<property name="FilterTags" value="MC_playerBlocks,SC_playerHelpers,SC_traps"/>
		</block>

		<block name="electricIronDoor">
			<property name="Extends" value="ironDoorWhite"/>
			<property name="CustomIconTint" value="00E5FF"/>
			<property name="TintColor" value="00E5FF"/>
			<property name="ParticleName" value="electric_fence_sparks"/>
			<property name="ParticleOffset" value="0.5,1,0.5"/>
			<property name="CreativeMode" value="Player"/>
			<property name="CustomIcon" value="ironDoorWhite"/>
			<property name="CanPickup" value="false"/>
			<property name="BuffsWhenWalkedOn" value="buffElectricFenceDoorTouch"/>
			<property name="ActiveRadiusEffects" value="buffElectricFenceDoorTouch,1.0"/>
			<property name="MaxDamage" value="5000"/>
			<property class="UpgradeBlock">
				<property name="ToBlock" value="electricIronDoorOff"/>
				<property name="Item" value="electricToggleWireTool"/>
				<property name="ItemCount" value="0"/>
				<property name="UpgradeHitCount" value="1"/>
			</property>
			<property name="FilterTags" value="MC_playerBlocks,SC_playerHelpers,SC_traps"/>
		</block>

		<block name="electricVaultDoorOff">
			<property name="Extends" value="vaultDoor01"/>
			<property name="CreativeMode" value="Player"/>
			<property name="CustomIcon" value="vaultDoor01"/>
			<property name="CanPickup" value="false"/>
			<property name="MaxDamage" value="14000"/>
			<property class="UpgradeBlock">
				<property name="ToBlock" value="electricVaultDoor"/>
				<property name="Item" value="electricToggleWireTool"/>
				<property name="ItemCount" value="0"/>
				<property name="UpgradeHitCount" value="1"/>
			</property>
			<property name="FilterTags" value="MC_playerBlocks,SC_playerHelpers,SC_traps"/>
		</block>
		<block name="electricVaultDoor">
			<property name="Extends" value="vaultDoor01"/>
			<property name="CustomIconTint" value="00E5FF"/>
			<property name="TintColor" value="00E5FF"/>
			<property name="ParticleName" value="electric_fence_sparks"/>
			<property name="ParticleOffset" value="0.5,1,0.5"/>
			<property name="CreativeMode" value="Player"/>
			<property name="CustomIcon" value="vaultDoor01"/>
			<property name="CanPickup" value="false"/>
			<property name="BuffsWhenWalkedOn" value="buffElectricFenceDoorTouch"/>
			<property name="ActiveRadiusEffects" value="buffElectricFenceDoorTouch,1.0"/>
			<property name="MaxDamage" value="14000"/>
			<property class="UpgradeBlock">
				<property name="ToBlock" value="electricVaultDoorOff"/>
				<property name="Item" value="electricToggleWireTool"/>
				<property name="ItemCount" value="0"/>
				<property name="UpgradeHitCount" value="1"/>
			</property>
			<property name="FilterTags" value="MC_playerBlocks,SC_playerHelpers,SC_traps"/>
		</block>

		<block name="electricGarageDoor3x3Off">
			<property name="Extends" value="ironGarageDoorWhite"/>
			<property name="CreativeMode" value="Player"/>
			<property name="CustomIcon" value="ironGarageDoorWhite"/>
			<property name="CanPickup" value="false"/>
			<property name="MaxDamage" value="30000"/>
			<property class="UpgradeBlock">
				<property name="ToBlock" value="electricGarageDoor3x3"/>
				<property name="Item" value="electricToggleWireTool"/>
				<property name="ItemCount" value="0"/>
				<property name="UpgradeHitCount" value="1"/>
			</property>
			<property name="FilterTags" value="MC_playerBlocks,SC_playerHelpers,SC_traps"/>
		</block>

		<block name="electricGarageDoor3x3">
			<property name="Extends" value="ironGarageDoorWhite"/>
			<property name="CustomIconTint" value="00E5FF"/>
			<property name="TintColor" value="00E5FF"/>
			<property name="ParticleName" value="electric_fence_sparks"/>
			<property name="ParticleOffset" value="0.5,1,0.5"/>
			<property name="CreativeMode" value="Player"/>
			<property name="CustomIcon" value="ironGarageDoorWhite"/>
			<property name="CanPickup" value="false"/>
			<property name="BuffsWhenWalkedOn" value="buffElectricFenceDoorTouch"/>
			<property name="ActiveRadiusEffects" value="buffElectricFenceDoorTouch,1.0"/>
			<property name="MaxDamage" value="30000"/>
			<property class="UpgradeBlock">
				<property name="ToBlock" value="electricGarageDoor3x3Off"/>
				<property name="Item" value="electricToggleWireTool"/>
				<property name="ItemCount" value="0"/>
				<property name="UpgradeHitCount" value="1"/>
			</property>
			<property name="FilterTags" value="MC_playerBlocks,SC_playerHelpers,SC_traps"/>
		</block>

		<block name="electricIronHatchOff">
			<property name="Extends" value="cellarDoorDoubleIron"/>
			<property name="CreativeMode" value="Player"/>
			<property name="CustomIcon" value="cellarDoorDoubleIron"/>
			<property name="CanPickup" value="false"/>
			<property name="MaxDamage" value="5000"/>
			<property class="UpgradeBlock">
				<property name="ToBlock" value="electricIronHatch"/>
				<property name="Item" value="electricToggleWireTool"/>
				<property name="ItemCount" value="0"/>
				<property name="UpgradeHitCount" value="1"/>
			</property>
			<property name="FilterTags" value="MC_playerBlocks,SC_playerHelpers,SC_traps"/>
		</block>

		<block name="electricIronHatch">
			<property name="Extends" value="cellarDoorDoubleIron"/>
			<property name="CustomIconTint" value="00E5FF"/>
			<property name="TintColor" value="00E5FF"/>
			<property name="ParticleName" value="electric_fence_sparks"/>
			<property name="ParticleOffset" value="0.5,1,0.5"/>
			<property name="CreativeMode" value="Player"/>
			<property name="CustomIcon" value="cellarDoorDoubleIron"/>
			<property name="CanPickup" value="false"/>
			<property name="BuffsWhenWalkedOn" value="buffElectricFenceDoorTouch"/>
			<property name="ActiveRadiusEffects" value="buffElectricFenceDoorTouch,1.0"/>
			<property name="MaxDamage" value="5000"/>
			<property class="UpgradeBlock">
				<property name="ToBlock" value="electricIronHatchOff"/>
				<property name="Item" value="electricToggleWireTool"/>
				<property name="ItemCount" value="0"/>
				<property name="UpgradeHitCount" value="1"/>
			</property>
			<property name="FilterTags" value="MC_playerBlocks,SC_playerHelpers,SC_traps"/>
		</block>
		<block name="electricVaultHatchOff">
			<property name="Extends" value="cellarDoorDoubleSteel"/>
			<property name="CreativeMode" value="Player"/>
			<property name="CustomIcon" value="cellarDoorDoubleSteel"/>
			<property name="CanPickup" value="false"/>
			<property name="MaxDamage" value="14000"/>
			<property class="UpgradeBlock">
				<property name="ToBlock" value="electricVaultHatch"/>
				<property name="Item" value="electricToggleWireTool"/>
				<property name="ItemCount" value="0"/>
				<property name="UpgradeHitCount" value="1"/>
			</property>
			<property name="FilterTags" value="MC_playerBlocks,SC_playerHelpers,SC_traps"/>
		</block>

		<block name="electricVaultHatch">
			<property name="Extends" value="cellarDoorDoubleSteel"/>
			<property name="CustomIconTint" value="00E5FF"/>
			<property name="TintColor" value="00E5FF"/>
			<property name="ParticleName" value="electric_fence_sparks"/>
			<property name="ParticleOffset" value="0.5,1,0.5"/>
			<property name="CreativeMode" value="Player"/>
			<property name="CustomIcon" value="cellarDoorDoubleSteel"/>
			<property name="CanPickup" value="false"/>
			<property name="BuffsWhenWalkedOn" value="buffElectricFenceDoorTouch"/>
			<property name="ActiveRadiusEffects" value="buffElectricFenceDoorTouch,1.0"/>
			<property name="MaxDamage" value="14000"/>
			<property class="UpgradeBlock">
				<property name="ToBlock" value="electricVaultHatchOff"/>
				<property name="Item" value="electricToggleWireTool"/>
				<property name="ItemCount" value="0"/>
				<property name="UpgradeHitCount" value="1"/>
			</property>
			<property name="FilterTags" value="MC_playerBlocks,SC_playerHelpers,SC_traps"/>
		</block>

		<block name="electricIronCellarDoorOff">
			<property name="Extends" value="cellarDoorDoubleIron"/>
			<property name="CreativeMode" value="Player"/>
			<property name="CustomIcon" value="cellarDoorDoubleIron"/>
			<property name="CanPickup" value="false"/>
			<property name="MaxDamage" value="5000"/>
			<property class="UpgradeBlock">
				<property name="ToBlock" value="electricIronCellarDoor"/>
				<property name="Item" value="electricToggleWireTool"/>
				<property name="ItemCount" value="0"/>
				<property name="UpgradeHitCount" value="1"/>
			</property>
			<property name="FilterTags" value="MC_playerBlocks,SC_playerHelpers,SC_traps"/>
		</block>

		<block name="electricIronCellarDoor">
			<property name="Extends" value="cellarDoorDoubleIron"/>
			<property name="CustomIconTint" value="00E5FF"/>
			<property name="TintColor" value="00E5FF"/>
			<property name="ParticleName" value="electric_fence_sparks"/>
			<property name="ParticleOffset" value="0.5,1,0.5"/>
			<property name="CreativeMode" value="Player"/>
			<property name="CustomIcon" value="cellarDoorDoubleIron"/>
			<property name="CanPickup" value="false"/>
			<property name="BuffsWhenWalkedOn" value="buffElectricFenceDoorTouch"/>
			<property name="ActiveRadiusEffects" value="buffElectricFenceDoorTouch,1.0"/>
			<property name="MaxDamage" value="5000"/>
			<property class="UpgradeBlock">
				<property name="ToBlock" value="electricIronCellarDoorOff"/>
				<property name="Item" value="electricToggleWireTool"/>
				<property name="ItemCount" value="0"/>
				<property name="UpgradeHitCount" value="1"/>
			</property>
			<property name="FilterTags" value="MC_playerBlocks,SC_playerHelpers,SC_traps"/>
		</block>

		<block name="electricSteelCellarDoorOff">
			<property name="Extends" value="cellarDoorDoubleSteel"/>
			<property name="CreativeMode" value="Player"/>
			<property name="CustomIcon" value="cellarDoorDoubleSteel"/>
			<property name="CanPickup" value="false"/>
			<property name="MaxDamage" value="14000"/>
			<property class="UpgradeBlock">
				<property name="ToBlock" value="electricSteelCellarDoor"/>
				<property name="Item" value="electricToggleWireTool"/>
				<property name="ItemCount" value="0"/>
				<property name="UpgradeHitCount" value="1"/>
			</property>
			<property name="FilterTags" value="MC_playerBlocks,SC_playerHelpers,SC_traps"/>
		</block>
		<block name="electricSteelCellarDoor">
			<property name="Extends" value="cellarDoorDoubleSteel"/>
			<property name="CustomIconTint" value="00E5FF"/>
			<property name="TintColor" value="00E5FF"/>
			<property name="ParticleName" value="electric_fence_sparks"/>
			<property name="ParticleOffset" value="0.5,1,0.5"/>
			<property name="CreativeMode" value="Player"/>
			<property name="CustomIcon" value="cellarDoorDoubleSteel"/>
			<property name="CanPickup" value="false"/>
			<property name="BuffsWhenWalkedOn" value="buffElectricFenceDoorTouch"/>
			<property name="ActiveRadiusEffects" value="buffElectricFenceDoorTouch,1.0"/>
			<property name="MaxDamage" value="14000"/>
			<property class="UpgradeBlock">
				<property name="ToBlock" value="electricSteelCellarDoorOff"/>
				<property name="Item" value="electricToggleWireTool"/>
				<property name="ItemCount" value="0"/>
				<property name="UpgradeHitCount" value="1"/>
			</property>
			<property name="FilterTags" value="MC_playerBlocks,SC_playerHelpers,SC_traps"/>
		</block>

		<block name="electricIronFloorGrateOff">
			<property name="Extends" value="corrugatedMetalNoUpgradeMaster"/>
			<property name="CreativeMode" value="Player"/>
			<property name="CustomIcon" value="corrugatedMetalShapes"/>
			<property name="CanPickup" value="false"/>
			<property name="Shape" value="New"/>
			<property name="Model" value="@:Shapes/plate.fbx"/>
			<property name="Material" value="Miron_bars"/>
			<property name="AllowAllRotations" value="true"/>
			<property name="LightOpacity" value="0"/>
			<property name="WaterFlow" value="permitted"/>
			<property name="MaxDamage" value="2500"/>
			<property class="UpgradeBlock">
				<property name="ToBlock" value="electricIronFloorGrate"/>
				<property name="Item" value="electricToggleWireTool"/>
				<property name="ItemCount" value="0"/>
				<property name="UpgradeHitCount" value="1"/>
			</property>
			<property name="FilterTags" value="MC_playerBlocks,SC_playerHelpers,SC_traps"/>
		</block>

		<block name="electricIronFloorGrate">
			<property name="Extends" value="corrugatedMetalNoUpgradeMaster"/>
			<property name="CreativeMode" value="Player"/>
			<property name="CustomIcon" value="corrugatedMetalShapes"/>
			<property name="CanPickup" value="false"/>
			<property name="Shape" value="New"/>
			<property name="Model" value="@:Shapes/plate.fbx"/>
			<property name="Material" value="Miron_bars"/>
			<property name="AllowAllRotations" value="true"/>
			<property name="LightOpacity" value="0"/>
			<property name="WaterFlow" value="permitted"/>
			<property name="CustomIconTint" value="00E5FF"/>
			<property name="TintColor" value="00E5FF"/>
			<property name="ParticleName" value="electric_fence_sparks"/>
			<property name="ParticleOffset" value="0.5,0.2,0.5"/>
			<property name="BuffsWhenWalkedOn" value="buffElectricFenceDoorTouch"/>
			<property name="ActiveRadiusEffects" value="buffElectricFenceDoorTouch,1.0"/>
			<property name="MaxDamage" value="2500"/>
			<property class="UpgradeBlock">
				<property name="ToBlock" value="electricIronFloorGrateOff"/>
				<property name="Item" value="electricToggleWireTool"/>
				<property name="ItemCount" value="0"/>
				<property name="UpgradeHitCount" value="1"/>
			</property>
			<property name="FilterTags" value="MC_playerBlocks,SC_playerHelpers,SC_traps"/>
		</block>

		<block name="ndcHeatedFloorGrate">
			<property name="Extends" value="corrugatedMetalNoUpgradeMaster"/>
			<property name="CreativeMode" value="Player"/>
			<property name="CustomIcon" value="corrugatedMetalShapes"/>
			<property name="CanPickup" value="false"/>
			<property name="Shape" value="New"/>
			<property name="Model" value="@:Shapes/plate.fbx"/>
			<property name="Material" value="Miron_bars"/>
			<property name="AllowAllRotations" value="true"/>
			<property name="LightOpacity" value="0"/>
			<property name="WaterFlow" value="permitted"/>
			<property name="TintColor" value="FF8833"/>
			<property name="CustomIconTint" value="FF8833"/>
			<property name="BuffsWhenWalkedOn" value="buffNdcHeatedGrateWarmth"/>
			<property name="ActiveRadiusEffects" value="buffNdcHeatedGrateWarmth,2.5"/>
			<property name="MaxDamage" value="2500"/>
			<property name="FilterTags" value="MC_playerBlocks,SC_playerHelpers,SC_decor"/>
		</block>
		<block name="ndcChemicalShowerOff">
			<property name="Extends" value="showerHead"/>
			<property name="CreativeMode" value="Player"/>
			<property name="CustomIcon" value="showerHead"/>
			<property name="CustomIconTint" value="7CF7FF"/>
			<property name="CanPickup" value="false"/>
			<property name="Collide" value="melee"/>
			<property name="LightOpacity" value="0"/>
			<property name="TintColor" value="446677"/>
			<property name="MaxDamage" value="2500"/>
			<property class="UpgradeBlock">
				<property name="ToBlock" value="ndcChemicalShower"/>
				<property name="Item" value="itemAntibioticScrub"/>
				<property name="ItemCount" value="0"/>
				<property name="UpgradeHitCount" value="1"/>
			</property>
			<property name="FilterTags" value="MC_playerBlocks,SC_playerHelpers,SC_decor"/>
		</block>

		<block name="ndcChemicalShower">
			<property name="Extends" value="showerHead"/>
			<property name="BuffsWhenWalkedOn" value="buffNdcChemShowerCleanse"/>
			<property name="ActiveRadiusEffects" value="buffNdcChemShowerCleanse,2.5"/>
			<property name="CreativeMode" value="Player"/>
			<property name="CustomIcon" value="showerHead"/>
			<property name="CustomIconTint" value="00FFFF"/>
			<property name="CanPickup" value="false"/>
			<property name="Collide" value="melee"/>
			<property name="LightOpacity" value="0"/>
			<property name="TintColor" value="7CF7FF"/>
			<property name="ParticleName" value="electric_fence_sparks"/>
			<property name="ParticleOffset" value="0.5,-0.5,0.5"/>
			<property name="MaxDamage" value="2500"/>
			<property class="UpgradeBlock">
				<property name="ToBlock" value="ndcChemicalShowerOff"/>
				<property name="Item" value="itemAntibioticScrub"/>
				<property name="ItemCount" value="0"/>
				<property name="UpgradeHitCount" value="1"/>
			</property>
			<property name="FilterTags" value="MC_playerBlocks,SC_playerHelpers,SC_decor"/>
		</block>

		<block name="ndcAirPurifierOff">
			<property name="Extends" value="corrugatedMetalNoUpgradeMaster"/>
			<property name="CreativeMode" value="Player"/>
			<property name="CustomIcon" value="toolBellows"/>
			<property name="CustomIconTint" value="A8FFF0"/>
			<property name="CanPickup" value="false"/>
			<property name="Shape" value="New"/>
			<property name="Model" value="@:Shapes/Cube.fbx"/>
			<property name="TintColor" value="557777"/>
			<property name="MaxDamage" value="1500"/>
			<property class="UpgradeBlock">
				<property name="ToBlock" value="ndcAirPurifier"/>
				<property name="Item" value="electricToggleWireTool"/>
				<property name="ItemCount" value="0"/>
				<property name="UpgradeHitCount" value="1"/>
			</property>
			<property name="FilterTags" value="MC_playerBlocks,SC_playerHelpers,SC_decor"/>
		</block>

		<block name="ndcAirPurifier">
			<property name="Extends" value="corrugatedMetalNoUpgradeMaster"/>
			<property name="BuffsWhenWalkedOn" value="buffNdcAirPurifyCleanse"/>
			<property name="ActiveRadiusEffects" value="buffNdcAirPurifyCleanse,2.0"/>
			<property name="CreativeMode" value="Player"/>
			<property name="CustomIcon" value="toolBellows"/>
			<property name="CustomIconTint" value="00FFD5"/>
			<property name="CanPickup" value="false"/>
			<property name="Shape" value="New"/>
			<property name="Model" value="@:Shapes/Cube.fbx"/>
			<property name="TintColor" value="A8FFF0"/>
			<property name="MaxDamage" value="1500"/>
			<property class="UpgradeBlock">
				<property name="ToBlock" value="ndcAirPurifierOff"/>
				<property name="Item" value="electricToggleWireTool"/>
				<property name="ItemCount" value="0"/>
				<property name="UpgradeHitCount" value="1"/>
			</property>
			<property name="FilterTags" value="MC_playerBlocks,SC_playerHelpers,SC_decor"/>
		</block>

		<block name="ndcAddonBench">
			<property name="Class" value="Workstation"/>
			<property class="Workstation">
				<property name="Modules" value="output"/>
				<property name="CraftingAreaRecipes" value="ndcAddonBench"/>
			</property>
			<property name="CreativeMode" value="Player"/>
			<property name="CustomIcon" value="workbench"/>
			<property name="CustomIconTint" value="00E5FF"/>
			<property name="CanPickup" value="false"/>
			<property name="DisplayType" value="blockMulti"/>
			<property name="WorkstationIcon" value="ui_game_symbol_workbench"/>
			<property name="WorkstationWindow" value="workstation_workbench"/>
			<property name="Stacknumber" value="1"/>
			<property name="Material" value="Mmetal"/>
			<property name="Shape" value="ModelEntity"/>
			<property name="Model" value="@:Entities/Crafting/combineWorkbenchPrefab.prefab"/>
			<property name="ModelOffset" value="0,0,0"/>
			<property name="MultiBlockDim" value="2,2,1"/>
			<property name="ImposterDontBlock" value="true"/>
			<property name="WaterFlow" value="permitted"/>
			<property name="Place" value="TowardsPlacerInverted"/>
			<property name="OnlySimpleRotations" value="true"/>
			<property name="IsTerrainDecoration" value="true"/>
			<property name="StabilitySupport" value="false"/>
			<property name="MaxDamage" value="800"/>
			<property name="OpenSound" value="combine_station_open"/>
			<property name="CloseSound" value="combine_station_close"/>
			<property name="SoundPickup" value="workbench_grab"/>
			<property name="SoundPlace" value="workbench_place"/>
			<property class="RepairItems">
				<property name="resourceForgedIron" value="10"/>
				<property name="resourceMechanicalParts" value="5"/>
			</property>
			<property name="Group" value="Building,TCScience,advBuilding"/>
			<property name="FilterTags" value="MC_playerBlocks,SC_decor"/>
		</block>

		<block name="ndcWindowShutterClosed">
			<property name="Extends" value="steelMaster"/>
			<property name="CreativeMode" value="Player"/>
			<property name="CustomIcon" value="shuttersSteel01"/>
			<property name="Shape" value="New"/>
			<property name="Model" value="@:Shapes/plate_centered.fbx"/>
			<property name="AllowAllRotations" value="true"/>
			<property name="Texture" value="356"/>
			<property name="TintColor" value="5A6570"/>
			<property name="Collide" value="sight,movement,melee,bullet,arrow,rocket"/>
			<property name="MaxDamage" value="15000"/>
			<property class="UpgradeBlock">
				<property name="ToBlock" value="ndcWindowShutterOpen"/>
				<property name="Item" value="electricToggleWireTool"/>
				<property name="ItemCount" value="0"/>
				<property name="UpgradeHitCount" value="1"/>
			</property>
		</block>

		<block name="ndcWindowShutterOpen">
			<property name="Extends" value="steelMaster"/>
			<property name="CreativeMode" value="Player"/>
			<property name="CustomIcon" value="jailBarsWhite"/>
			<property name="Shape" value="New"/>
			<property name="Model" value="@:Shapes/iron_bars_centered.fbx"/>
			<property name="AllowAllRotations" value="true"/>
			<property name="LightOpacity" value="1"/>
			<property name="WaterFlow" value="permitted"/>
			<property name="Collide" value="movement,melee,rocket"/>
			<property name="MaxDamage" value="15000"/>
			<property class="UpgradeBlock">
				<property name="ToBlock" value="ndcWindowShutterClosed"/>
				<property name="Item" value="electricToggleWireTool"/>
				<property name="ItemCount" value="0"/>
				<property name="UpgradeHitCount" value="1"/>
			</property>
		</block>

		<block name="ndcSlidingGateClosed">
			<property name="Extends" value="steelMaster"/>
			<property name="CreativeMode" value="Player"/>
			<property name="CustomIcon" value="jailBarsWhite"/>
			<property name="CanPickup" value="false"/>
			<property name="Shape" value="ModelEntity"/>
			<property name="Model" value="@:Entities/Doors/jailDoor/jailBarsPrefab.prefab"/>
			<property name="ModelOffset" value="0,0,0"/>
			<property name="MultiBlockDim" value="1,2,1"/>
			<property name="ImposterDontBlock" value="true"/>
			<property name="LightOpacity" value="1"/>
			<property name="WaterFlow" value="permitted"/>
			<property name="Collide" value="sight,movement,melee,bullet,arrow,rocket"/>
			<property name="MaxDamage" value="15000"/>
			<property class="UpgradeBlock">
				<property name="ToBlock" value="ndcSlidingGateOpen"/>
				<property name="Item" value="electricToggleWireTool"/>
				<property name="ItemCount" value="0"/>
				<property name="UpgradeHitCount" value="1"/>
			</property>
			<property name="Group" value="Building,TCScience,advBuilding"/>
			<property name="FilterTags" value="MC_playerBlocks,SC_playerHelpers,SC_decor"/>
		</block>
		<block name="ndcSlidingGateOpen">
			<property name="Extends" value="steelMaster"/>
			<property name="CreativeMode" value="Player"/>
			<property name="CustomIcon" value="jailBarsWhite"/>
			<property name="CanPickup" value="false"/>
			<property name="Shape" value="ModelEntity"/>
			<property name="Model" value="@:Entities/Doors/jailDoor/jailBarsPrefab.prefab"/>
			<property name="ModelOffset" value="0.45,0,0"/>
			<property name="MultiBlockDim" value="1,2,1"/>
			<property name="ImposterDontBlock" value="true"/>
			<property name="LightOpacity" value="1"/>
			<property name="WaterFlow" value="permitted"/>
			<property name="Collide" value="melee"/>
			<property name="MaxDamage" value="15000"/>
			<property class="UpgradeBlock">
				<property name="ToBlock" value="ndcSlidingGateClosed"/>
				<property name="Item" value="electricToggleWireTool"/>
				<property name="ItemCount" value="0"/>
				<property name="UpgradeHitCount" value="1"/>
			</property>
			<property name="FilterTags" value="MC_playerBlocks,SC_playerHelpers,SC_decor"/>
		</block>

		<block name="ndcWaterWhitePhosphorus">
			<property name="Extends" value="concreteNoUpgradeMaster"/>
			<property name="CreativeMode" value="Player"/>
			<property name="CustomIcon" value="terrWaterPOI"/>
			<property name="CustomIconTint" value="FF6A00"/>
			<property name="BuffsWhenWalkedOn" value="buffBurningEnvironment"/>
			<property name="ActiveRadiusEffects" value="buffBurningEnvironment,2.5"/>
		</block>
		<block name="ndcWaterDiseaseRiddled">
			<property name="Extends" value="concreteNoUpgradeMaster"/>
			<property name="CreativeMode" value="Player"/>
			<property name="CustomIcon" value="terrWaterPOI"/>
			<property name="CustomIconTint" value="6B8E23"/>
			<property name="BuffsWhenWalkedOn" value="buffNdcBioInfection"/>
			<property name="ActiveRadiusEffects" value="buffNdcBioInfection,2.5"/>
		</block>
		<block name="ndcWaterFreezing">
			<property name="Extends" value="concreteNoUpgradeMaster"/>
			<property name="CreativeMode" value="Player"/>
			<property name="CustomIcon" value="terrWaterPOI"/>
			<property name="CustomIconTint" value="66D9FF"/>
			<property name="BuffsWhenWalkedOn" value="buffElementFreezing"/>
			<property name="ActiveRadiusEffects" value="buffElementFreezing,2.5"/>
		</block>
		<block name="ndcWaterRadioactive">
			<property name="Extends" value="concreteNoUpgradeMaster"/>
			<property name="CreativeMode" value="Player"/>
			<property name="CustomIcon" value="terrWaterPOI"/>
			<property name="CustomIconTint" value="A6FF00"/>
			<property name="BuffsWhenWalkedOn" value="buffRadiation03"/>
			<property name="ActiveRadiusEffects" value="buffRadiation03,2.5"/>
		</block>
		<block name="ndcWaterIndustrialRunoff">
			<property name="Extends" value="concreteNoUpgradeMaster"/>
			<property name="CreativeMode" value="Player"/>
			<property name="CustomIcon" value="terrWaterPOI"/>
			<property name="CustomIconTint" value="D4FF33"/>
			<property name="BuffsWhenWalkedOn" value="buffNdcAcidBurn"/>
			<property name="ActiveRadiusEffects" value="buffNdcAcidBurn,2.5"/>
		</block>
		<block name="ndcWaterBoiling">
			<property name="Extends" value="concreteNoUpgradeMaster"/>
			<property name="CreativeMode" value="Player"/>
			<property name="CustomIcon" value="terrWaterPOI"/>
			<property name="CustomIconTint" value="FF3B30"/>
			<property name="BuffsWhenWalkedOn" value="buffNdcDesertHeat"/>
			<property name="ActiveRadiusEffects" value="buffNdcDesertHeat,2.5"/>
		</block>
		<block name="ndcAirPyrophoricVapor">
			<property name="Extends" value="concreteNoUpgradeMaster"/>
			<property name="CreativeMode" value="Player"/>
			<property name="CustomIcon" value="concreteShapes"/>
			<property name="CustomIconTint" value="FF6A00"/>
			<property name="BuffsWhenWalkedOn" value="buffBurningEnvironment"/>
			<property name="ActiveRadiusEffects" value="buffBurningEnvironment,2.5"/>
		</block>
		<block name="ndcAirBioaerosolCloud">
			<property name="Extends" value="concreteNoUpgradeMaster"/>
			<property name="CreativeMode" value="Player"/>
			<property name="CustomIcon" value="concreteShapes"/>
			<property name="CustomIconTint" value="6B8E23"/>
			<property name="BuffsWhenWalkedOn" value="buffNdcBioInfection"/>
			<property name="ActiveRadiusEffects" value="buffNdcBioInfection,2.5"/>
		</block>
		<block name="ndcAirLiquidNitrogenVapor">
			<property name="Extends" value="concreteNoUpgradeMaster"/>
			<property name="CreativeMode" value="Player"/>
			<property name="CustomIcon" value="concreteShapes"/>
			<property name="CustomIconTint" value="66D9FF"/>
			<property name="BuffsWhenWalkedOn" value="buffElementFreezing"/>
			<property name="ActiveRadiusEffects" value="buffElementFreezing,2.5"/>
		</block>
		<block name="ndcAirRadonGas">
			<property name="Extends" value="concreteNoUpgradeMaster"/>
			<property name="CreativeMode" value="Player"/>
			<property name="CustomIcon" value="concreteShapes"/>
			<property name="CustomIconTint" value="A6FF00"/>
			<property name="BuffsWhenWalkedOn" value="buffRadiation03"/>
			<property name="ActiveRadiusEffects" value="buffRadiation03,2.5"/>
		</block>
		<block name="ndcAirSulfuricGas">
			<property name="Extends" value="concreteNoUpgradeMaster"/>
			<property name="CreativeMode" value="Player"/>
			<property name="CustomIcon" value="concreteShapes"/>
			<property name="CustomIconTint" value="D4FF33"/>
			<property name="BuffsWhenWalkedOn" value="buffNdcAcidBurn"/>
			<property name="ActiveRadiusEffects" value="buffNdcAcidBurn,2.5"/>
		</block>
		<block name="ndcAirCarbonDioxide">
			<property name="Extends" value="concreteNoUpgradeMaster"/>
			<property name="CreativeMode" value="Player"/>
			<property name="CustomIcon" value="concreteShapes"/>
			<property name="CustomIconTint" value="B0BEC5"/>
			<property name="BuffsWhenWalkedOn" value="buffNdcSuffocation"/>
			<property name="ActiveRadiusEffects" value="buffNdcSuffocation,2.5"/>
		</block>
		<block name="ndcAirSuperheatedSteam">
			<property name="Extends" value="concreteNoUpgradeMaster"/>
			<property name="CreativeMode" value="Player"/>
			<property name="CustomIcon" value="concreteShapes"/>
			<property name="CustomIconTint" value="FF3B30"/>
			<property name="BuffsWhenWalkedOn" value="buffNdcDesertHeat"/>
			<property name="ActiveRadiusEffects" value="buffNdcDesertHeat,2.5"/>
		</block>
	</append>
</configs>

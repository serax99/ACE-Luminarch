-- Luminarch: buff bot. Looks like the Tower Guardian (35273). See Luminarch/BUFF-BOT.md
DELETE FROM `weenie` WHERE `class_Id` = 4500000;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500000, 'lum4500000-arcaneguardian', 10, '2026-12-27 00:00:00') /* Creature */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500000,   1,         16) /* ItemType - Creature */
     , (4500000,   2,         13) /* CreatureType - Golem */
     , (4500000,   6,         -1) /* ItemsCapacity */
     , (4500000,   7,         -1) /* ContainersCapacity */
     , (4500000,  16,         32) /* ItemUseable - Remote */
     , (4500000,  25,        750) /* Level */
     , (4500000,  27,         32) /* ArmorType */
     , (4500000,  93,       1032) /* PhysicsState - ReportCollisions, Gravity */
     , (4500000,  95,          8) /* RadarBlipColor - Yellow */
     , (4500000, 133,          4) /* ShowableOnRadar - ShowAlways */
     , (4500000, 134,         16) /* PlayerKillerStatus - RubberGlue */;

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500000,   1, True ) /* Stuck */
     , (4500000,  12, True ) /* ReportCollisions */
     , (4500000,  13, False) /* Ethereal */
     , (4500000,  14, True ) /* GravityStatus */
     , (4500000,  19, False) /* Attackable */
     , (4500000, 45001, True ) /* BuffBot */;

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (4500000,  39,     1.3) /* DefaultScale. The monster has 3 */
     , (4500000,  54,       3) /* UseRadius */;

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500000,   1, 'Arcane Guardian') /* Name */
     , (4500000,   5, 'Buff Bot') /* Template */;

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500000,   1,   33560279) /* Setup */
     , (4500000,   2,  150995334) /* MotionTable */
     , (4500000,   3,  536870933) /* SoundTable */
     , (4500000,   4,  805306368) /* CombatTable */
     , (4500000,   7,  268436634) /* ClothingBase */
     , (4500000,   8,  100674350) /* Icon */
     , (4500000,  22,  872415269) /* PhysicsEffectTable */;

INSERT INTO `weenie_properties_attribute` (`object_Id`, `type`, `init_Level`, `level_From_C_P`, `c_P_Spent`)
VALUES (4500000,   1,  490, 0, 0) /* Strength */
     , (4500000,   2, 1000, 0, 0) /* Endurance */
     , (4500000,   3,  430, 0, 0) /* Quickness */
     , (4500000,   4,  350, 0, 0) /* Coordination */
     , (4500000,   5,  450, 0, 0) /* Focus */
     , (4500000,   6,  500, 0, 0) /* Self */;

INSERT INTO `weenie_properties_attribute_2nd` (`object_Id`, `type`, `init_Level`, `level_From_C_P`, `c_P_Spent`, `current_Level`)
VALUES (4500000,   1,  9500, 0, 0, 10000) /* MaxHealth */
     , (4500000,   3,  9000, 0, 0, 10000) /* MaxStamina */
     , (4500000,   5,  9500, 0, 0, 10000) /* MaxMana */;

INSERT INTO `weenie_properties_create_list` (`object_Id`, `destination_Type`, `weenie_Class_Id`, `stack_Size`, `palette`, `shade`, `try_To_Bond`)
VALUES (4500000, 2, 35297, 1, 0, 1, False) /* Greatsword of Flame and Light, wielded */;

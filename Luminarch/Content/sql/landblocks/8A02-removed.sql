-- Luminarch: takes the Tumerok Camps portal out of the Facility Hub, where the Eater wing is now. The added portals are in 8A02-custom.sql.
-- ACE's other objects there stay as they are, so they still get its updates
DELETE FROM `landblock_instance` WHERE `guid` = 0x78A02072 AND `weenie_Class_Id` = 42174;

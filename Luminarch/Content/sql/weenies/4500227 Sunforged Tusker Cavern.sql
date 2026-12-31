-- Luminarch: leads to our version of this dungeon, landblock 5C43 in variation 2. Property 45001 is the variation, 45002 the enlightenments and 45003 the Creature augmentations a player needs
DELETE FROM `weenie` WHERE `class_Id` = 4500227;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500227, 'lum4500227-sunforgedtuskercavern', 7, '2026-12-30 00:00:00') /* Portal */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500227, 1, 65536)
     , (4500227, 16, 32)
     , (4500227, 93, 3084)
     , (4500227, 111, 49)
     , (4500227, 133, 4)
     , (4500227, 45001, 2)
     , (4500227, 45002, 85)
     , (4500227, 45003, 600);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500227, 1, True)
     , (4500227, 11, False)
     , (4500227, 12, True)
     , (4500227, 13, True)
     , (4500227, 15, True);

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (4500227, 54, -0.1);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500227, 1, 'Sunforged Tusker Cavern');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500227, 1, 33555923)
     , (4500227, 2, 150994947)
     , (4500227, 8, 100667499);

INSERT INTO `weenie_properties_position` (`object_Id`, `position_Type`, `obj_Cell_Id`, `origin_X`, `origin_Y`, `origin_Z`, `angles_W`, `angles_X`, `angles_Y`, `angles_Z`)
VALUES (4500227, 2, 0x5C430272, 90.2216, -136.362, 12.005, 1, 0, 0, 0);

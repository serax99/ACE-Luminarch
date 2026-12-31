-- Luminarch: leads to our version of this dungeon, landblock 5748 in variation 2. Property 45001 is the variation, 45002 the enlightenments and 45003 the Creature augmentations a player needs
DELETE FROM `weenie` WHERE `class_Id` = 4500221;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500221, 'lum4500221-glimmeringtuskerburrow', 7, '2026-12-30 00:00:00') /* Portal */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500221, 1, 65536)
     , (4500221, 16, 32)
     , (4500221, 86, 235)
     , (4500221, 93, 3084)
     , (4500221, 111, 49)
     , (4500221, 133, 4)
     , (4500221, 45001, 2);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500221, 1, True)
     , (4500221, 11, False)
     , (4500221, 12, True)
     , (4500221, 13, True)
     , (4500221, 15, True);

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (4500221, 54, -0.1);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500221, 1, 'Glimmering Tusker Burrow');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500221, 1, 33554867)
     , (4500221, 2, 150994947)
     , (4500221, 8, 100667499);

INSERT INTO `weenie_properties_position` (`object_Id`, `position_Type`, `obj_Cell_Id`, `origin_X`, `origin_Y`, `origin_Z`, `angles_W`, `angles_X`, `angles_Y`, `angles_Z`)
VALUES (4500221, 2, 0x57480210, 148.378, -2.8159, 0.005, 1, 0, 0, 0);

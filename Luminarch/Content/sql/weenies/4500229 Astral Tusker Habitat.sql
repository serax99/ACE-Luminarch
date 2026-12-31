-- Luminarch: leads to our version of this dungeon, landblock 5B47 in variation 2. Property 45001 is the variation, 45002 the enlightenments and 45003 the Creature augmentations a player needs
DELETE FROM `weenie` WHERE `class_Id` = 4500229;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500229, 'lum4500229-astraltuskerhabitat', 7, '2026-12-30 00:00:00') /* Portal */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500229, 1, 65536)
     , (4500229, 16, 32)
     , (4500229, 93, 3084)
     , (4500229, 111, 49)
     , (4500229, 133, 4)
     , (4500229, 45001, 2)
     , (4500229, 45002, 125)
     , (4500229, 45003, 1040);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500229, 1, True)
     , (4500229, 11, False)
     , (4500229, 12, True)
     , (4500229, 13, True)
     , (4500229, 15, True);

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (4500229, 54, -0.1);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500229, 1, 'Astral Tusker Habitat');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500229, 1, 33555926)
     , (4500229, 2, 150994947)
     , (4500229, 8, 100667499);

INSERT INTO `weenie_properties_position` (`object_Id`, `position_Type`, `obj_Cell_Id`, `origin_X`, `origin_Y`, `origin_Z`, `angles_W`, `angles_X`, `angles_Y`, `angles_Z`)
VALUES (4500229, 2, 0x5B470177, 46.8239, -6.53167, 0.005, 1, 0, 0, 0);

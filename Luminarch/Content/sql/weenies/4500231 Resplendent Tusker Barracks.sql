-- Luminarch: leads to our version of this dungeon, landblock 5A48 in variation 2. Property 45001 is the variation, 45002 the enlightenments and 45003 the Creature augmentations a player needs
DELETE FROM `weenie` WHERE `class_Id` = 4500231;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500231, 'lum4500231-resplendenttuskerbarracks', 7, '2026-12-30 00:00:00') /* Portal */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500231, 1, 65536)
     , (4500231, 16, 32)
     , (4500231, 93, 3084)
     , (4500231, 111, 49)
     , (4500231, 133, 4)
     , (4500231, 45001, 2)
     , (4500231, 45002, 145)
     , (4500231, 45003, 1325);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500231, 1, True)
     , (4500231, 11, False)
     , (4500231, 12, True)
     , (4500231, 13, True)
     , (4500231, 15, True);

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (4500231, 54, -0.1);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500231, 1, 'Resplendent Tusker Barracks');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500231, 1, 33555926)
     , (4500231, 2, 150994947)
     , (4500231, 8, 100667499);

INSERT INTO `weenie_properties_position` (`object_Id`, `position_Type`, `obj_Cell_Id`, `origin_X`, `origin_Y`, `origin_Z`, `angles_W`, `angles_X`, `angles_Y`, `angles_Z`)
VALUES (4500231, 2, 0x5A4801B5, 40, -170, 0.005, 1, 0, 0, 0);

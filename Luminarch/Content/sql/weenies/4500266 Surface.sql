-- Luminarch: the exit of Incandescent Ancient Empyrean Grotto, to its portal in the normal world. Made by creature-tools/overworld.py
DELETE FROM `weenie` WHERE `class_Id` = 4500266;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500266, 'lum4500266-surface', 7, '2026-12-30 00:00:00') /* Portal */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500266, 1, 65536)
     , (4500266, 16, 32)
     , (4500266, 93, 3084)
     , (4500266, 111, 49)
     , (4500266, 133, 4);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500266, 1, True)
     , (4500266, 11, False)
     , (4500266, 12, True)
     , (4500266, 13, True)
     , (4500266, 15, True);

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (4500266, 54, -0.1);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500266, 1, 'Surface');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500266, 1, 33554867)
     , (4500266, 2, 150994947)
     , (4500266, 8, 100667499);

INSERT INTO `weenie_properties_position` (`object_Id`, `position_Type`, `obj_Cell_Id`, `origin_X`, `origin_Y`, `origin_Z`, `angles_W`, `angles_X`, `angles_Y`, `angles_Z`)
VALUES (4500266, 2, 0x1AB70039, 169.53, 6.68, 89.118, 0.83147, 0, 0, 0.55557);

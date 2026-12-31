-- Luminarch: a random spawn of tier 4: Blazing Olthoi, or one of the four others of its kind and tier. Made by creature-tools/overworld.py
DELETE FROM `weenie` WHERE `class_Id` = 4500244;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500244, 'lum4500244-blazingolthoispawn', 1, '2026-12-30 00:00:00') /* Generic */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500244, 81, 1)
     , (4500244, 82, 1)
     , (4500244, 93, 1044);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500244, 1, True)
     , (4500244, 11, True)
     , (4500244, 18, True);

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (4500244, 41, 600)
     , (4500244, 43, 5);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500244, 1, 'Blazing Olthoi Spawn');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500244, 1, 33555051)
     , (4500244, 8, 100667494);

INSERT INTO `weenie_properties_generator` (`object_Id`, `probability`, `weenie_Class_Id`, `delay`, `init_Create`, `max_Create`, `when_Create`, `where_Create`, `stack_Size`, `palette_Id`, `shade`, `obj_Cell_Id`, `origin_X`, `origin_Y`, `origin_Z`, `angles_W`, `angles_X`, `angles_Y`, `angles_Z`)
VALUES (4500244, 0.5, 4501044, 600, 1, 1, 1, 2, -1, 0, 0, 0, 0, 0, 0, 1, 0, 0, 0/* Blazing Olthoi */)
     , (4500244, 0.8, 4501046, 600, 1, 1, 1, 2, -1, 0, 0, 0, 0, 0, 0, 1, 0, 0, 0/* Blazing Olthoi Soldier */)
     , (4500244, 0.86, 4501047, 600, 1, 1, 1, 2, -1, 0, 0, 0, 0, 0, 0, 1, 0, 0, 0/* Blazing Carenzi */)
     , (4500244, 0.92, 4501048, 600, 1, 1, 1, 2, -1, 0, 0, 0, 0, 0, 0, 1, 0, 0, 0/* Blazing Mercenary */)
     , (4500244, 1.0, 4501049, 600, 1, 1, 1, 2, -1, 0, 0, 0, 0, 0, 0, 1, 0, 0, 0/* Blazing Hea Shaman */);

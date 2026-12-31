-- Luminarch: a random spawn of tier 6: Incandescent Olthoi seven times of ten, else another creature of the tier. Made by creature-tools/overworld.py
DELETE FROM `weenie` WHERE `class_Id` = 4500246;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500246, 'lum4500246-incandescentolthoispawn', 1, '2026-12-30 00:00:00') /* Generic */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500246, 81, 1)
     , (4500246, 82, 1)
     , (4500246, 93, 1044);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500246, 1, True)
     , (4500246, 11, True)
     , (4500246, 18, True);

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (4500246, 41, 600)
     , (4500246, 43, 5);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500246, 1, 'Incandescent Olthoi Spawn');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500246, 1, 33555051)
     , (4500246, 8, 100667494);

INSERT INTO `weenie_properties_generator` (`object_Id`, `probability`, `weenie_Class_Id`, `delay`, `init_Create`, `max_Create`, `when_Create`, `where_Create`, `stack_Size`, `palette_Id`, `shade`, `obj_Cell_Id`, `origin_X`, `origin_Y`, `origin_Z`, `angles_W`, `angles_X`, `angles_Y`, `angles_Z`)
VALUES (4500246, 0.7, 4501064, 600, 1, 1, 1, 2, -1, 0, 0, 0, 0, 0, 0, 1, 0, 0, 0/* Incandescent Olthoi */)
     , (4500246, 0.8, 4501061, 600, 1, 1, 1, 2, -1, 0, 0, 0, 0, 0, 0, 1, 0, 0, 0/* Incandescent Golem */)
     , (4500246, 0.9, 4501062, 600, 1, 1, 1, 2, -1, 0, 0, 0, 0, 0, 0, 1, 0, 0, 0/* Incandescent Ruschk */)
     , (4500246, 1, 4501063, 600, 1, 1, 1, 2, -1, 0, 0, 0, 0, 0, 0, 1, 0, 0, 0/* Incandescent Undead */);

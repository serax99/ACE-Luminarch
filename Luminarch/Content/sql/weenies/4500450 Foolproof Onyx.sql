-- Luminarch: tinkering. Onyx that can't fail. The same as 36624, Foolproof Imperial Topaz. See Luminarch/TINKERING.md
DELETE FROM `weenie` WHERE `class_Id` = 4500450;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500450, 'luminarch-foolproof-onyx', 44, '2027-01-01 00:00:00') /* CraftTool */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500450, 1, 128)
     , (4500450, 3, 14)
     , (4500450, 5, 5)
     , (4500450, 11, 1)
     , (4500450, 12, 1)
     , (4500450, 13, 5)
     , (4500450, 15, 30)
     , (4500450, 16, 524296)
     , (4500450, 19, 30)
     , (4500450, 26, 1)
     , (4500450, 33, 1)
     , (4500450, 91, 100)
     , (4500450, 92, 100)
     , (4500450, 93, 1044)
     , (4500450, 94, 33025)
     , (4500450, 105, 100)
     , (4500450, 131, 32)
     , (4500450, 151, 9)
     , (4500450, 170, 10);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500450, 22, True)
     , (4500450, 23, True);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500450, 1, 'Foolproof')
     , (4500450, 14, 'Apply this material to a treasure-generated magic-casting implement that does nether damage, or has no damage type of its own, to imbue the target with Nether Rending. Nether Rending gives it the ability to make its opponent vulnerable to nether attacks. The amount of vulnerability depends on the skill of the wielder. This effect does not stack with Vulnerability spells.')
     , (4500450, 15, 'Chips of onyx. This material is of such exquisite quality that using it to imbue an item is guaranteed to succeed.');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500450, 1, 33554817)
     , (4500450, 3, 536870932)
     , (4500450, 6, 67111919)
     , (4500450, 7, 268436874)
     , (4500450, 8, 100686616)
     , (4500450, 22, 872415275)
     , (4500450, 50, 100673287);

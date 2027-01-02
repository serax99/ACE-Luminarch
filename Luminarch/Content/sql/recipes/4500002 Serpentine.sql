-- Luminarch: leech. Serpentine lets a weapon give back some of its damage as health. An ordinary tinker, not an imbue. See Luminarch/TINKERING.md
DELETE FROM `recipe` WHERE `id` = 4500002;

INSERT INTO `recipe` (`id`, `unknown_1`, `skill`, `difficulty`, `salvage_Type`, `success_W_C_I_D`, `success_Amount`, `success_Message`, `fail_W_C_I_D`, `fail_Amount`, `fail_Message`, `success_Destroy_Source_Chance`, `success_Destroy_Source_Amount`, `success_Destroy_Source_Message`, `success_Destroy_Target_Chance`, `success_Destroy_Target_Amount`, `success_Destroy_Target_Message`, `fail_Destroy_Source_Chance`, `fail_Destroy_Source_Amount`, `fail_Destroy_Source_Message`, `fail_Destroy_Target_Chance`, `fail_Destroy_Target_Amount`, `fail_Destroy_Target_Message`, `data_Id`, `last_Modified`)
VALUES (4500002, 0, 28 /* WeaponTinkering */, 0, 1, 0, 0, 'You apply the serpentine.', 0, 0, 'You apply the serpentine, but in the process you destroy the target.', 1, 1, NULL, 0, 0, NULL, 1, 1, NULL, 1, 1, NULL, 0, '2027-01-02 00:00:00');

INSERT INTO `recipe_requirements_int` (`recipe_Id`, `index`, `stat`, `value`, `enum`, `message`)
VALUES (4500002, 0, 105, 1, 2, 'The target item cannot be tinkered!')
     , (4500002, 0, 171, 10, 3, 'The target item has been tinkered too many times already!')
     , (4500002, 0, 45009, 1, 3, 'The target item has Leech already!')
     , (4500002, 1, 92, 100, 2, 'The material is not complete!');

INSERT INTO `recipe_mod` (`recipe_Id`, `executes_On_Success`, `health`, `stamina`, `mana`, `unknown_7`, `data_Id`, `unknown_9`, `instance_Id`)
VALUES (4500002, True, 0, 0, 0, False, 939585538 /* 0x3800F002 */, 0, 0)
     , (4500002, True, 0, 0, 0, False, 0, 0, 0);

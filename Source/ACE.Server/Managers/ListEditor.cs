using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace ACE.Server.Managers
{
    /// <summary>
    /// Luminarch: website. Changes one of our lists in a file while the server runs.<para />
    /// A change only gets into the file if the whole list is still right with it.
    /// </summary>
    /// <param name="reload">Called after the file has changed. Returns what is wrong with it, or null</param>
    public abstract class ListEditor(string file, Func<string> reload)
    {
        private const int MaxUndo = 50;

        private readonly object sync = new();
        private readonly List<(string Before, string After, string What)> changes = [];

        public static string GetVersion(string text) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(text)))[..16];

        /// <exception cref="InvalidDataException">Something in the list is wrong. The message says what.</exception>
        protected abstract void Check(string text);

        protected (string Version, string Text, string Undo) Read()
        {
            lock (sync)
            {
                var text = File.ReadAllText(file);

                return (GetVersion(text), text, changes.LastOrDefault() is { What: not null } last && last.After == text ? last.What : null);
            }
        }

        /// <param name="version">What the change was made for. If the file is another one by now, nothing changes</param>
        /// <param name="change">Gets the old text. Returns the new one and what has changed in it, or what is wrong</param>
        /// <returns>What is wrong, or null</returns>
        protected string Change(string version, Func<string, (string Text, string What, string Error)> change)
        {
            lock (sync)
            {
                string before = null, after = null, what = null;

                var error = Save(version, text =>
                {
                    before = text;
                    (after, what, var problem) = change(text);

                    return (after, problem);
                });

                if (error != null || before == after)
                    return error;

                changes.Add((before, after, what));

                if (changes.Count > MaxUndo)
                    changes.RemoveAt(0);

                return null;
            }
        }

        public string Undo(string version)
        {
            lock (sync)
            {
                if (changes.Count == 0)
                    return "There is nothing to undo since the server has started.";

                var last = changes[^1];

                if (Save(version, text => (last.Before, text == last.After ? null : "The file was changed by hand since then, so that can't be undone here.")) is { } error)
                    return error;

                changes.RemoveAt(changes.Count - 1);

                return null;
            }
        }

        private string Save(string version, Func<string, (string Text, string Error)> change)
        {
            try
            {
                var before = File.ReadAllText(file);

                if (GetVersion(before) != version)
                    return "The list has changed in the meantime. Reload the page, then repeat your change.";

                var (text, error) = change(before);

                if (error != null)
                    return error;

                Check(text);

                // so that the file is never there by half
                File.WriteAllText($"{file}.tmp", text);
                File.Move($"{file}.tmp", file, true);

                return reload();
            }
            catch (Exception ex) when (ex is InvalidDataException or IOException or UnauthorizedAccessException)
            {
                return ex.Message;
            }
        }
    }
}

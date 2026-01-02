import re
import os

file_path = r'f:\NSO\Assets\Resources\master\Tooltip.asset'

def clean_tooltip():
    if not os.path.exists(file_path):
        print(f"File not found: {file_path}")
        return

    with open(file_path, 'r', encoding='utf-8') as f:
        content = f.read()

    # Split into header and entries
    # The file starts with Unity YAML header, then the first entry starts with "  - Id:"
    # We need to be careful not to split the header.
    
    # Find the first occurrence of "  - Id:"
    first_entry_index = content.find("  - Id:")
    if first_entry_index == -1:
        print("No entries found.")
        return

    header = content[:first_entry_index]
    body = content[first_entry_index:]

    # Split body by "  - Id:"
    # We use a lookahead to keep the delimiter
    entries = re.split(r'(?=\n  - Id:)', "\n" + body)
    
    # The first element might be empty due to the initial newline
    if entries[0].strip() == "":
        entries.pop(0)

    seen_ids = set()
    unique_entries = []

    print(f"Found {len(entries)} entries.")

    for entry in entries:
        # Extract ID
        match = re.search(r'Id: "([^"]+)"', entry)
        if match:
            entry_id = match.group(1)
            if entry_id in seen_ids:
                print(f"Removing duplicate ID: {entry_id}")
                continue
            seen_ids.add(entry_id)
            unique_entries.append(entry.strip())
        else:
            # If no ID found (shouldn't happen if split correctly), keep it?
            # Or maybe it's a malformed chunk.
            print("Warning: Entry without ID found, skipping.")
            continue

    # Reconstruct file
    new_content = header + "\n".join(unique_entries)
    
    # Ensure it ends with newline if needed
    if not new_content.endswith("\n"):
        new_content += "\n"

    with open(file_path, 'w', encoding='utf-8') as f:
        f.write(new_content)

    print("Cleaned Tooltip.asset")

if __name__ == "__main__":
    clean_tooltip()

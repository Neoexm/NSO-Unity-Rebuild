import re
import os

file_path = r'f:\NSO\Assets\Resources\master\Tooltip.asset'

if not os.path.exists(file_path):
    print(f"File not found: {file_path}")
    exit(1)

with open(file_path, 'r', encoding='utf-8') as f:
    content = f.read()

def fix_multiline_string(match):
    s = match.group(0)
    if '\n' in s:
        # Replace physical newline and following indentation with a single space
        # We assume the newline was introduced by word wrapping
        fixed = re.sub(r'\n\s*', ' ', s)
        return fixed
    return s

# Regex to find strings in double quotes.
# (?:[^"\\]|\\.)*? matches any character that is not a quote or backslash, OR an escaped character.
# DOTALL is needed so that . (inside the non-capturing group if I used .) matches newlines.
# But here I explicitly list chars.
# Wait, [^"\\] matches newline. So I don't strictly need DOTALL if I construct the class right.
# But let's use DOTALL and . just to be safe if I change it.
# Actually, my regex `(?:[^"\\]|\\.)*?` matches newlines because `[^"\\]` matches newlines.
pattern = r'"((?:[^"\\]|\\.)*?)"'

regex = re.compile(pattern, re.DOTALL)

new_content = regex.sub(fix_multiline_string, content)

with open(file_path, 'w', encoding='utf-8') as f:
    f.write(new_content)

print("Fixed Tooltip.asset")

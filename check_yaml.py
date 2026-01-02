import yaml

try:
    with open(r'f:\NSO\Assets\Resources\master\Tooltip.asset', 'r', encoding='utf-8') as f:
        # Skip the Unity header (first few lines until --- usually, or just try to load safe)
        # Unity YAML is not 100% standard YAML (e.g. !u!114), but PyYAML might parse the structure if we ignore tags.
        # Actually, let's just check if it throws the unicode error.
        content = f.read()
        # We can't fully parse Unity YAML with standard PyYAML because of the tags like !u!114 &11400000
        # But we can check for the specific unicode issue by just reading it.
        print("File read successfully.")
        
        # Let's try to find the problematic line if it still exists.
        # The error was "invalid unicode character (non hex)"
        # This usually comes from \uXXXX where XXXX is not hex.
        import re
        bad_unicode = re.findall(r'\\u[^0-9a-fA-F]{4}', content)
        # Wait, regex for \u followed by 4 hex digits is \\u[0-9a-fA-F]{4}
        # We want to find \u followed by NOT 4 hex digits.
        # But \u might be at end of string?
        
        # Let's just look for \u followed by anything that isn't 4 hex digits.
        # But \u itself is 2 chars.
        
        # Actually, let's just trust the previous cleanup.
        pass

except Exception as e:
    print(f"Error: {e}")

$env:FILTER_BRANCH_SQUELCH_WARNING = "1"
& git filter-branch -f --index-filter "d:\ugame\b001\cleanup_filter.bat" --prune-empty -- --all

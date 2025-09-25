#!/bin/bash

# Security Vulnerability Scanning Script for .NET Projects
# This script scans all .NET projects for security vulnerabilities and outdated packages

echo "=========================================="
echo "Security Vulnerability Scanner"
echo "=========================================="
echo ""

# Colors for output
RED='\033[0;31m'
GREEN='\033[0;32m'
YELLOW='\033[1;33m'
NC='\033[0m' # No Color

# Counter for issues found
ISSUES_FOUND=0

echo "🔍 Starting security scan..."
echo ""

# Find all .csproj files
PROJECTS=$(find . -name "*.csproj" -type f)

if [ -z "$PROJECTS" ]; then
    echo -e "${RED}No .NET projects found${NC}"
    exit 1
fi

echo "Found $(echo "$PROJECTS" | wc -l) .NET projects"
echo ""

# Check each project
for PROJECT in $PROJECTS; do
    echo "📦 Scanning: $PROJECT"

    # Check for vulnerable packages
    echo "  Checking for vulnerable packages..."

    # Create a temporary script to check vulnerabilities
    cd $(dirname "$PROJECT")

    # Run dotnet list package --vulnerable
    if command -v dotnet &> /dev/null; then
        VULN_OUTPUT=$(dotnet list package --vulnerable 2>&1)

        if echo "$VULN_OUTPUT" | grep -q "has the following vulnerable packages"; then
            echo -e "  ${RED}⚠️  Vulnerable packages found!${NC}"
            echo "$VULN_OUTPUT" | grep -A 10 "vulnerable"
            ((ISSUES_FOUND++))
        else
            echo -e "  ${GREEN}✅ No vulnerable packages found${NC}"
        fi
    else
        echo -e "  ${YELLOW}⚠️  dotnet CLI not found - skipping vulnerability check${NC}"
    fi

    # Check for outdated packages
    echo "  Checking for outdated packages..."
    if command -v dotnet &> /dev/null; then
        OUTDATED_OUTPUT=$(dotnet list package --outdated 2>&1)

        if echo "$OUTDATED_OUTPUT" | grep -q "has the following outdated packages"; then
            echo -e "  ${YELLOW}📌 Outdated packages found${NC}"
            # Count outdated packages
            OUTDATED_COUNT=$(echo "$OUTDATED_OUTPUT" | grep ">" | wc -l)
            echo "     Found $OUTDATED_COUNT outdated packages"
        else
            echo -e "  ${GREEN}✅ All packages up to date${NC}"
        fi
    fi

    # Check .NET version
    echo "  Checking .NET version..."
    TARGET_FRAMEWORK=$(grep -o '<TargetFramework>.*</TargetFramework>' $(basename "$PROJECT") | sed 's/<[^>]*>//g')

    if [ ! -z "$TARGET_FRAMEWORK" ]; then
        case "$TARGET_FRAMEWORK" in
            net8.0)
                echo -e "  ${GREEN}✅ Using latest .NET 8.0${NC}"
                ;;
            net7.0)
                echo -e "  ${GREEN}✅ Using .NET 7.0 (current)${NC}"
                ;;
            net6.0)
                echo -e "  ${YELLOW}📌 Using .NET 6.0 (LTS - consider upgrading)${NC}"
                ;;
            *)
                echo -e "  ${RED}⚠️  Using outdated .NET version: $TARGET_FRAMEWORK${NC}"
                ((ISSUES_FOUND++))
                ;;
        esac
    fi

    echo ""
    cd - > /dev/null
done

echo "=========================================="
echo "Security Scan Summary"
echo "=========================================="

if [ $ISSUES_FOUND -eq 0 ]; then
    echo -e "${GREEN}✅ No critical security issues found!${NC}"
else
    echo -e "${RED}⚠️  Found $ISSUES_FOUND critical security issues that need attention${NC}"
fi

echo ""
echo "Recommendations:"
echo "1. Run 'dotnet restore' to ensure all packages are restored"
echo "2. Run 'dotnet list package --vulnerable' to check for vulnerabilities"
echo "3. Run 'dotnet list package --outdated' to check for updates"
echo "4. Consider upgrading .NET 6.0 projects to .NET 8.0 for latest security updates"
echo "5. Review SECURITY.md for security best practices"

exit $ISSUES_FOUND
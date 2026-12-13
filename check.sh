#!/bin/bash

# Цвета для красивого вывода
GREEN='\033[0;32m'
BLUE='\033[0;34m'
CYAN='\033[0;36m'
NC='\033[0m' # No Color

echo -e "${GREEN}=== ДЕРЕВО ФАЙЛОВ ===${NC}"
# Функция для вывода дерева
print_tree() {
    local dir="$1"
    local indent="$2"
    local ignore=".git|bin|obj|.vs|.DS_Store|node_modules|packages"
    
    for item in "$dir"/*; do
        [ -e "$item" ] || continue
        local basename=$(basename "$item")
        
        if [[ "$basename" =~ ^($ignore)$ ]]; then continue; fi
        
        if [ -d "$item" ]; then
            echo "${indent}📁 $basename/"
            print_tree "$item" "$indent  "
        else
            echo "${indent}📄 $basename"
        fi
    done
}

print_tree "." ""
echo -e "\n${GREEN}=== СОДЕРЖИМОЕ ФАЙЛОВ ===${NC}"

# Поиск всех файлов .cs и .csproj, исключая системные папки
find . -type f \( -name "*.cs" -o -name "*.csproj" \) \
    -not -path "*/bin/*" \
    -not -path "*/obj/*" \
    -not -path "*/.git/*" \
    -not -path "*/.vs/*" | sort | while read -r file; do
    
    echo -e "\n${BLUE}======================================================${NC}"
    echo -e "${CYAN}📄 ФАЙЛ: ${file}${NC}"
    echo -e "${BLUE}======================================================${NC}"
    
    # Вывод содержимого файла
    cat "$file"
    echo "" # Пустая строка для отступа
done

echo -e "\n${GREEN}=== КОНЕЦ ПРОВЕРКИ ===${NC}"
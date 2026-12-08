# Kerbal Nonsense build helper.
#
# Typical use:
#   make                 # build and stage GameData/KerbalNonsense
#   make dist            # build and create dist/KerbalNonsense-<version>.zip
#   make install KSP_ROOT="/path/to/Kerbal Space Program"

SHELL := /bin/bash

CONFIG ?= Release
DOTNET ?= dotnet
PYTHON ?= python3

# KSP_ROOT is where "make install" copies the mod.
# KSP_REF_ROOT optionally overrides the KSP install used for compile-time
# references (defaults to KerbalNonsense.csproj.user / the csproj default).
KSP_ROOT ?=
KSP_REF_ROOT ?=

VERSION_FILE := GameData/KerbalNonsense/KerbalNonsense.version
VERSION := $(shell sed -n 's/.*"VERSION"[[:space:]]*:[[:space:]]*"\([^"]*\)".*/\1/p' $(VERSION_FILE))
MOD_DIR := GameData/KerbalNonsense
PLUGIN_DIR := $(MOD_DIR)/Plugins
DLL := bin/$(CONFIG)/KerbalNonsense.dll
DIST_DIR := dist
DIST_ZIP := $(DIST_DIR)/KerbalNonsense-$(VERSION).zip

ifeq ($(strip $(KSP_REF_ROOT)),)
KSP_ARG :=
else
KSP_ARG := -p:KSPRoot="$(KSP_REF_ROOT)"
endif

.DEFAULT_GOAL := all
.PHONY: all build bundle dist install clean help

all: bundle

build:
	$(DOTNET) build -c $(CONFIG) $(KSP_ARG)

bundle: build
	@mkdir -p "$(PLUGIN_DIR)"
	@cp "$(DLL)" "$(PLUGIN_DIR)/KerbalNonsense.dll"
	@echo "Bundled mod folder: $(MOD_DIR)"

dist: bundle
	@if [ -z "$(VERSION)" ]; then echo "Could not read VERSION from $(VERSION_FILE)"; exit 1; fi
	@mkdir -p "$(DIST_DIR)"
	@rm -f "$(DIST_ZIP)"
	@$(PYTHON) -c "import zipfile; z=zipfile.ZipFile('$(DIST_ZIP)','w',zipfile.ZIP_DEFLATED); z.write('$(MOD_DIR)/KerbalNonsense.version','$(MOD_DIR)/KerbalNonsense.version'); z.write('$(PLUGIN_DIR)/KerbalNonsense.dll','$(PLUGIN_DIR)/KerbalNonsense.dll'); z.write('README.md','$(MOD_DIR)/README.md'); z.write('LICENSE','$(MOD_DIR)/LICENSE'); z.close()"
	@echo "Created release archive: $(DIST_ZIP)"

install: bundle
	@if [ -z "$(strip $(KSP_ROOT))" ]; then echo "KSP_ROOT is not set. Usage: make install KSP_ROOT='/path/to/Kerbal Space Program'"; exit 1; fi
	@mkdir -p "$(KSP_ROOT)/GameData/KerbalNonsense/Plugins"
	@cp "$(DLL)" "$(KSP_ROOT)/GameData/KerbalNonsense/Plugins/KerbalNonsense.dll"
	@cp "$(VERSION_FILE)" "$(KSP_ROOT)/GameData/KerbalNonsense/KerbalNonsense.version"
	@echo "Installed into: $(KSP_ROOT)/GameData/KerbalNonsense"

clean:
	@$(DOTNET) clean -c $(CONFIG) >/dev/null 2>&1 || true
	@rm -rf "$(PLUGIN_DIR)" "$(DIST_DIR)"
	@echo "Removed build output, staged plugin, and dist archives."

help:
	@echo "Kerbal Nonsense targets:"
	@echo "  make              Build and stage GameData/KerbalNonsense"
	@echo "  make build        Compile only"
	@echo "  make bundle       Compile and copy the DLL into GameData/KerbalNonsense/Plugins"
	@echo "  make dist         Compile and create dist/KerbalNonsense-$(VERSION).zip"
	@echo "  make install      Compile and install into KSP_ROOT/GameData/KerbalNonsense"
	@echo "  make clean        Remove build output, staged plugin, and dist archives"
	@echo ""
	@echo "Optional:"
	@echo "  KSP_ROOT='/path/to/Kerbal Space Program'  install destination for 'make install'"
	@echo "  KSP_REF_ROOT='/path/to/KSP'              compile-time reference install (optional)"

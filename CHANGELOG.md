# Change Log

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/)

## [1.3.0.0] - 2026-12-30

### Fixed

* Fix numeric text boxes accepting digits before a minus sign ([#2](https://github.com/sashimi343/StarmyKnife/pull/2))
* Fix plugin search box not letting you clear or replace the selected plugin name ([#3](https://github.com/sashimi343/StarmyKnife/pull/3))

### Changed

* Redesign the UI for clearer layout and faster operation ([#5](https://github.com/sashimi343/StarmyKnife/pull/5))

## [1.2.3.0] - 2026-12-19

### Fixed

* The main window could not be moved by dragging the title bar on .NET 10. Update MahApps.Metro from 2.4.10 to 2.4.11.
* The background of disabled plugin boxes was not applied in the light theme.
* Custom theme resources from the previous theme remained after switching themes.
* Changing a plugin parameter triggered conversion on other pages, or more than once.
* The application crashed when the clipboard was locked by another application. It now shows a warning instead.
* The application exited after an unhandled exception. It now shows the error and keeps running.
* Generator: the count must be 1 or more, the Generate button is disabled while the input has errors, and the click-to-copy setting is now applied to the output.
* ListConverter: the move buttons were not updated after deleting a box.
* Click-to-copy on output text boxes copied the text when the scroll bar was clicked.

## [1.2.2.0] - 2026-11-14

### Changed

* Migrate target framework from .NET 8 to .NET 10. The framework-dependent package now requires .NET 10 Desktop Runtime.

## [1.2.1.0] - 2026-02-01

### Changed

* UlidGenerator supports output in UUID format.
* Modify to use only built-in plugins if loading an external plugin fails.

## [1.2.0.0] - 2025-11-23

### Added

* Functionality to temporarily disable the ChainConverter and ListConverter plugins during conversion.
* HelpText property to plugins and its parameters. This makes it possible to show help information for each plugin and its parameters in the UI.
* New builtin converters:
  * Swap endianness of input hex string
  * Transform CSV row

### Changed

* Improve the usability of the plugin search process.
* Add an option to ReplaceTextConverter to specify regular expression SingleLine or MultiLine.

## [1.1.0.0] - 2025-10-18

### Added

* Counter: tool for counting characters, words, lines, etc. in the input string
* New builtin converter:
  * Convert from/to quoted-printable encoding
  * Print input as hexdump format
  * Sort input items
  * Split and join by specified delimiters
  * Unique items extraction
  * Remove null (0x00) characters from input

## [1.0.2.0] - 2025-10-14

### Added

* New builtin converters
  * Narrow to wide / wide to narrow conversion
  * Unicode normalization (NFC, NFD, NFKC, NFKD)
  * Japanese hiragana to katakana / katakana to hiragana conversion

### Changed

* Synchronised scrolling of input and output rows in ListConverter

## [1.0.1.0] - 2025-09-30

### Added

* Settings of FontFamily and FontSize for input/output controls
* Splash screen

## [1.0.0.0] -2025-08-28

### Changed

* Separate interface for plug-ins in a separate project

## [0.2.3.0] - 2025-08-28

### Added

* Some converters
  * To Lower/Upper case
  * Change case (PascalCase, camelCase, snake_case, kebab-case, UPPER_SNAKE_CASE)

### Changed

* *PathFinder search results history can be saved

### Fixed

* Fix bugs in converters

## [0.2.2.0] - 2025-06-16

### Added

* Clipboard integration
* Converter reordering function

## [0.2.1.0] - 2025-03-22

### Added

* Generator plugins: RandomTextGenerator

### Changed

* Improove a style of PluginParameterBox view
* PluginBoxes are no longer selected when focusing on the Converter tab in ListConverter

## [0.2.0.0] - 2024-12-08

### Added

* List Converter: multi-input-multi-output string conversion tool

### Changed

* Add JSONpath search support to XPathFinder

### Fixed

* Fix a bug that `replace text (simple substitution)` converter cannot replace to tabs or newlines

## [0.1.0.0] - 2024-11-30

### Added

* Chain Converter: multi-step tool for string conversion
* Generator: tool for generate string of specified pattern
* Pretty Validator: tool for syntax checking, prettify, minify of string
* XPath Finder: tool for perform XPath searches on XML string
/******/ (() => { // webpackBootstrap
/******/ 	"use strict";
/******/ 	var __webpack_modules__ = ({

/***/ "./src/js/Subtheme.ts":
/*!****************************!*\
  !*** ./src/js/Subtheme.ts ***!
  \****************************/
/***/ (function() {


var __awaiter = (this && this.__awaiter) || function (thisArg, _arguments, P, generator) {
    function adopt(value) { return value instanceof P ? value : new P(function (resolve) { resolve(value); }); }
    return new (P || (P = Promise))(function (resolve, reject) {
        function fulfilled(value) { try { step(generator.next(value)); } catch (e) { reject(e); } }
        function rejected(value) { try { step(generator["throw"](value)); } catch (e) { reject(e); } }
        function step(result) { result.done ? resolve(result.value) : adopt(result.value).then(fulfilled, rejected); }
        step((generator = generator.apply(thisArg, _arguments || [])).next());
    });
};
var __generator = (this && this.__generator) || function (thisArg, body) {
    var _ = { label: 0, sent: function() { if (t[0] & 1) throw t[1]; return t[1]; }, trys: [], ops: [] }, f, y, t, g;
    return g = { next: verb(0), "throw": verb(1), "return": verb(2) }, typeof Symbol === "function" && (g[Symbol.iterator] = function() { return this; }), g;
    function verb(n) { return function (v) { return step([n, v]); }; }
    function step(op) {
        if (f) throw new TypeError("Generator is already executing.");
        while (g && (g = 0, op[0] && (_ = 0)), _) try {
            if (f = 1, y && (t = op[0] & 2 ? y["return"] : op[0] ? y["throw"] || ((t = y["return"]) && t.call(y), 0) : y.next) && !(t = t.call(y, op[1])).done) return t;
            if (y = 0, t) op = [op[0] & 2, t.value];
            switch (op[0]) {
                case 0: case 1: t = op; break;
                case 4: _.label++; return { value: op[1], done: false };
                case 5: _.label++; y = op[1]; op = [0]; continue;
                case 7: op = _.ops.pop(); _.trys.pop(); continue;
                default:
                    if (!(t = _.trys, t = t.length > 0 && t[t.length - 1]) && (op[0] === 6 || op[0] === 2)) { _ = 0; continue; }
                    if (op[0] === 3 && (!t || (op[1] > t[0] && op[1] < t[3]))) { _.label = op[1]; break; }
                    if (op[0] === 6 && _.label < t[1]) { _.label = t[1]; t = op; break; }
                    if (t && _.label < t[2]) { _.label = t[2]; _.ops.push(op); break; }
                    if (t[2]) _.ops.pop();
                    _.trys.pop(); continue;
            }
            op = body.call(thisArg, _);
        } catch (e) { op = [6, e]; y = 0; } finally { f = t = 0; }
        if (op[0] & 5) throw op[1]; return { value: op[0] ? op[1] : void 0, done: true };
    }
};
function searchFlows() {
    var searchInput = document.getElementById('searchInput');
    if (!searchInput) {
        console.error('searchInput not found');
        return;
    }
    var rows = document.querySelectorAll('table tbody tr');
    var rowsArray = Array.from(rows);
    var searchQuery = searchInput.value.toLowerCase();
    rowsArray.forEach(function (row) {
        var _a;
        var cell = row.querySelector('td:nth-child(1)');
        if (!cell) {
            console.error('Cell not found');
            return;
        }
        var flowName = ((_a = cell.textContent) === null || _a === void 0 ? void 0 : _a.toLowerCase()) || '';
        if (flowName.includes(searchQuery)) {
            // If it matches, display the row
            row.style.display = '';
        }
        else {
            row.style.display = 'none';
        }
    });
}
// Add event listener to the search input for real-time filtering
function confirmDelete() {
    return confirm("Are you sure you want to delete this subtheme?");
}
if (window.location.pathname === '/Subtheme') {
    var searchInput = document.getElementById('searchInput');
    if (searchInput) {
        searchInput.addEventListener('input', searchFlows);
    }
    else {
        console.error('searchInput not found');
    }
}
function fetchThemes() {
    return __awaiter(this, void 0, void 0, function () {
        var response;
        return __generator(this, function (_a) {
            switch (_a.label) {
                case 0: return [4 /*yield*/, fetch('/api/themes')];
                case 1:
                    response = _a.sent();
                    if (!response.ok) {
                        throw new Error('Failed to fetch themes');
                    }
                    return [4 /*yield*/, response.json()];
                case 2: return [2 /*return*/, _a.sent()];
            }
        });
    });
}
function populateThemesSelect() {
    return __awaiter(this, void 0, void 0, function () {
        var themes, selectElement_1, defaultOption, error_1;
        return __generator(this, function (_a) {
            switch (_a.label) {
                case 0:
                    _a.trys.push([0, 2, , 3]);
                    return [4 /*yield*/, fetchThemes()];
                case 1:
                    themes = _a.sent();
                    selectElement_1 = document.getElementById('theme');
                    selectElement_1.required = true;
                    selectElement_1.innerHTML = '';
                    defaultOption = new Option('Select a theme', '');
                    defaultOption.disabled = true;
                    defaultOption.selected = true;
                    selectElement_1.appendChild(defaultOption);
                    themes.forEach(function (theme) {
                        selectElement_1.appendChild(new Option(theme.name, theme.id.toString()));
                    });
                    return [3 /*break*/, 3];
                case 2:
                    error_1 = _a.sent();
                    console.error('Error fetching themes:', error_1);
                    return [3 /*break*/, 3];
                case 3: return [2 /*return*/];
            }
        });
    });
}
window.addEventListener('DOMContentLoaded', function () {
    populateThemesSelect();
});


/***/ })

/******/ 	});
/************************************************************************/
/******/ 	
/******/ 	// startup
/******/ 	// Load entry module and return exports
/******/ 	// This entry module is referenced by other modules so it can't be inlined
/******/ 	var __webpack_exports__ = {};
/******/ 	__webpack_modules__["./src/js/Subtheme.ts"]();
/******/ 	
/******/ })()
;
//# sourceMappingURL=Subtheme.entry.js.map
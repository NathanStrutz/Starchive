const path = require("path");
const fs = require("fs");

/**
 * Get the base file name, without a file extension
 * @param {string} fileName Full file name
 * @returns File name without the extension
 */
const getBase = (fileName) => fileName.replace(/^(.*)\.\w+$/i, "$1");

/**
 * Get a keyed collection of file stats
 * @param {String} folder
 * @param {Array<String>} files Array of file names
 * @returns an object of file stats keyed by the file names
 */
const getStats = async (folder, files) => {
  const fileStats = {};
  for (let file of files) {
    const filePath = path.join(folder, file);
    fileStats[file] = await fs.promises.stat(filePath);
  }
  return fileStats;
};

exports.getBase = getBase;
exports.getStats = getStats;

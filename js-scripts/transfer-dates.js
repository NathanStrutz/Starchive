/**
 * Transfer creation date and other attributes to converted files
 * Use with converted images and videos
 */

const path = require("path");
const fs = require("fs");
const util = require("node:util");
const exec = util.promisify(require("node:child_process").exec);
const { getBase, getStats } = require("./family-photo-utils");

const transferDates = async (folder = ".") => {
  // Matching file pairs is: [ {old:"vid.MOV", new: "vid.mkv"}, ]
  const getMatchingFilePairs = async () => {
    const allFiles = await fs.promises.readdir(folder);
    const fileSets = {}; // Map<[files]>

    for (let file of allFiles) {
      const baseFile = getBase(file).toLowerCase();
      if (fileSets[baseFile]) {
        fileSets[baseFile].push(file);
      } else {
        fileSets[baseFile] = [file];
      }
    }

    // Unique file SETS is arrays of files with the same base name
    // as opposed to unique file PAIRS, an array of {old,new} objects
    const uniqueFileSets = Object.keys(fileSets)
      .filter((set) => fileSets[set].length > 1)
      .map((set) => fileSets[set]);

    // cache the file stats for looking up later
    console.log("FLATS", uniqueFileSets.flat());
    const fileStats = await getStats(folder, uniqueFileSets.flat(2));

    const uniqueFilePairs = uniqueFileSets.reduce((pairs, set) => {
      let oldestFile = set[0];
      // determine which file in the set is the oldest
      for (let file of set) {
        if (fileStats[file].ctime < fileStats[oldestFile].ctime) {
          oldestFile = file;
        }
      }
      // create unique pairs for this set
      for (let file of set) {
        if (file === oldestFile) {
          continue;
        }
        pairs.push({ old: oldestFile, new: file });
      }
      return pairs;
    }, []);

    return uniqueFilePairs;
  };

  const files = await getMatchingFilePairs();

  for (let pair of files) {
    console.log(`Transferring attributes from "${pair.old}" to "${pair.new}"`);
    exec(
      `"c:\\Program Files\\Git\\usr\\bin\\touch.exe" -r "${pair.old}" "${pair.new}"`
    );
  }
};
transferDates(".");

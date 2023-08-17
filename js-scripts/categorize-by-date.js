/**
 * Categorize media files by their dates.
 * Puts them in subfolders: yyyy/mm mmmm/ (eg. 2020/03 March/).
 * Reads filesystem dates and file names to determine where to put them.
 */

const path = require("path");
const fs = require("fs/promises");
const { getStats } = require("./family-photo-utils");

const categorizeByDate = async (folder = ".") => {
  const allFiles = await fs.readdir(folder);

  const mediaTest = new RegExp("\\.(mov|mkv|mp4|mp5|m4v|avi|jpe?g|png)$", "i");
  const mediaFiles = allFiles.filter((f) => mediaTest.test(f));

  if (!mediaFiles.length) {
    console.log("No files found worth moving");
    return;
  }

  const fileStats = await getStats(folder, mediaFiles);
  const monthStringFormatter = Intl.DateTimeFormat("en-us", { month: "long" });
  const monthNumberFormatter = Intl.DateTimeFormat("en-us", {
    month: "2-digit",
  });

  for (let file of mediaFiles) {
    const stats = fileStats[file];
    let fileDate = stats.mtime;

    // prettier-ignore
    const fileDateRegex = new RegExp("^(20\\d\\d)([01]\\d)([0123]\\d)_(\\d\\d)(\\d\\d)(\\d\\d)");
    //                                  year       month     day        hour   minute  second

    if (fileDateRegex.test(file)) {
      const splitFileDates = fileDateRegex.exec(file);

      let dateFromName = new Date();
      dateFromName.setFullYear(Number(splitFileDates[1]));
      dateFromName.setMonth(Number(splitFileDates[2]) - 1);
      dateFromName.setDate(Number(splitFileDates[3]));
      dateFromName.setHours(Number(splitFileDates[4]));
      dateFromName.setMinutes(Number(splitFileDates[5]));
      dateFromName.setSeconds(Number(splitFileDates[6]));
      fileDate = dateFromName;
    }

    const y = fileDate.getFullYear();
    const mNumber = monthNumberFormatter.format(fileDate);
    const mString = monthStringFormatter.format(fileDate);
    const m = `${mNumber} ${mString}`;
    console.log(`Moving ${file} to ./${y}/${m}/`);

    const oldPath = path.join(folder, file);
    const newPath = path.join(folder, y.toString(), m, file);

    try {
      await fs.mkdir(path.join(folder, y.toString()));
    } catch {}
    try {
      await fs.mkdir(path.join(folder, y.toString(), m));
    } catch {}
    await fs.rename(oldPath, newPath);
  }

  console.log("Done!");
};

categorizeByDate(".");

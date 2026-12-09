const { execSync } = require('child_process')
const compressing = require('compressing')
const path = require('path')

main()

async function main() {
  const version = getVersion()
  const branch = getBranch()
  const commitHash = getCommitHash()
  const buildTime = getBuildTime()
  const versionInfo = `${version}_${buildTime}_${branch}_${commitHash}`
  console.info('[versionInfo]', versionInfo)

  console.log('build...')

  execSync('npm run build', { stdio: 'inherit' })

  console.log('build ok!')

  console.log('zip...')

  const zipFromPath = path.resolve(__dirname, '../dist/cms2-win32-x64/')
  const zipToPath = path.resolve(
    __dirname,
    `../dist/client-v${version}-win-x64.zip`
  )

  const fs = require('fs')
  const zipStream = new compressing.zip.Stream()

  // 读取源目录内容
  const files = fs.readdirSync(zipFromPath)

  // 逐个添加文件到zip流，并将它们放在client目录下
  for (const file of files) {
    const filePath = path.join(zipFromPath, file)

    await zipStream.addEntry(filePath, {
      ignoreBase: true,
      relativePath: `client/${file}`,
    })
  }

  // 创建输出流
  const outputStream = fs.createWriteStream(zipToPath)

  // 将压缩流连接到输出流
  zipStream.pipe(outputStream)

  // 确保流正确结束
  await new Promise((resolve, reject) => {
    outputStream.on('finish', /** @type {() => void} */ (resolve))
    outputStream.on('error', reject)

    // 在所有文件添加完毕后结束流
    zipStream.on('end', () => {
      outputStream.end()
    })
  })

  console.log('zip ok!')

  console.log('success!')

  execSync(`explorer.exe /select,"${zipToPath}" || echo 1`)
}

function getVersion() {
  return require('../package.json').version
}

function getBranch() {
  try {
    return require('child_process')
      .execSync('git symbolic-ref --short -q HEAD')
      .toString()
      .trim()
      .replace(/\//g, '_')
  } catch (_) {
    return '$branch'
  }
}

function getCommitHash() {
  try {
    return require('child_process')
      .execSync('git log --oneline -n 1')
      .toString()
      .slice(0, 7)
  } catch (_) {
    return '$commitHash'
  }
}

function getBuildTime() {
  return new Date()
    .toLocaleString('zh-CN')
    .split(/[/ :]/)
    .map((s) => s.padStart(2, '0'))
    .join('')
    .replace(/\d{6}$/, '_$&')
}

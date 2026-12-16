#pragma once
#include <stdexcept>
class TestDocument : public CG26W03MFCDoc {};
inline unsigned RunSelfTest() {
    unsigned count=0; bool success=true;
    auto require=[&](bool ok){if(!ok) throw std::runtime_error("assertion"); ++count;};
    try {
        TestDocument doc; require(doc.OnNewDocument()!=FALSE);
        require(doc.GetPoint() == CPoint(-100,-100));
        doc.SetPoint(CPoint(48,72));
        require(doc.GetPoint() == CPoint(48,72));
        require(doc.IsModified());
        CMemFile file;
        { CArchive ar(&file,CArchive::store); doc.Serialize(ar); ar.Close(); }
        file.SeekToBegin(); TestDocument copy;
        { CArchive ar(&file,CArchive::load); copy.Serialize(ar); ar.Close(); }
        require(copy.GetPoint()==CPoint(48,72));
        require(doc.OnNewDocument()!=FALSE); require(doc.GetPoint()==CPoint(-100,-100));
    } catch(CException* ex) {ex->Delete(); success=false;}
      catch(...) {success=false;}
    CStdioFile report(_T("test-result.json"),CFile::modeCreate|CFile::modeWrite|CFile::typeText);
    CString json; json.Format(_T("{\"success\": %s, \"assertions\": %u}\n"),success?_T("true"):_T("false"),count);
    report.WriteString(json); report.Close();
    return success?0:1;
}

#pragma once
#include <stdexcept>
class TestDocument : public CG26W03MFCDoc {};
inline unsigned RunSelfTest() {
    unsigned count=0; bool success=true;
    auto require=[&](bool ok){if(!ok) throw std::runtime_error("assertion"); ++count;};
    try {
        TestDocument doc; require(doc.OnNewDocument()!=FALSE);
        require(doc.GetPointsCount()==0);
        doc.RemoveLast(); require(doc.GetPointsCount()==0);
        doc.AddPoint(CPoint(48,72)); doc.AddPoint(CPoint(96,120));
        require(doc.GetPointsCount()==2 && doc.GetPoint(1)==CPoint(96,120));
        require(doc.IsModified());
        doc.RemoveLast(); require(doc.GetPointsCount()==1);
        CMemFile file;
        { CArchive ar(&file,CArchive::store); doc.Serialize(ar); ar.Close(); }
        file.SeekToBegin(); TestDocument copy;
        { CArchive ar(&file,CArchive::load); copy.Serialize(ar); ar.Close(); }
        require(copy.GetPointsCount()==1 && copy.GetPoint(0)==CPoint(48,72));
        require(doc.OnNewDocument()!=FALSE); require(doc.GetPointsCount()==0);
    } catch(CException* ex) {ex->Delete(); success=false;}
      catch(...) {success=false;}
    CStdioFile report(_T("test-result.json"),CFile::modeCreate|CFile::modeWrite|CFile::typeText);
    CString json; json.Format(_T("{\"success\": %s, \"assertions\": %u}\n"),success?_T("true"):_T("false"),count);
    report.WriteString(json); report.Close();
    return success?0:1;
}
